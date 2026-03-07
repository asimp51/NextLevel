using GRC.Authorization.Users;
using GRC.Common;
using GRC.Inpection;
using GRC.Inpection.Dtos;
using GRC.SalesVisitManager;

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.SalesVisitManager.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.UI;
using GRC.Storage;
using GRC.SalesVisitManager.Exporting;
using Newtonsoft.Json;

namespace GRC.SalesVisitManager
{
    [AbpAuthorize(AppPermissions.Pages_SalesVisits)]
    public class SalesVisitsAppService : GRCAppServiceBase, ISalesVisitsAppService
    {
        private readonly IRepository<SalesVisit> _salesVisitRepository;
        private readonly IRepository<User, long> _lookup_userRepository;
        private readonly IRepository<SalesCompany, int> _lookup_salesCompanyRepository;
        private readonly IRepository<SalesArea> _salesAreaRepository;
        private readonly IRepository<SalesService> _salesServiceRepository;
        private readonly IRepository<SalesVisitService> _salesVisitServiceRepository;
        private readonly IRepository<SalesWeeklyPlanItem> _salesWeeklyPlanItemRepository;
        private readonly IRepository<SalesTeam> _salesTeamRepository;
        private readonly IRepository<SalesTeamMember> _salesTeamMemberRepository;
        private readonly IRepository<SalesCompanyType> _salesCompanyTypeRepository;
        private readonly IRepository<Currency> _currencyRepository;
        private readonly IRepository<ApplicationReminder> _reminderRepository;
        private readonly ISalesDataExcelExporter _salesDataExcelExporter;
        public SalesVisitsAppService(IRepository<SalesVisit> salesVisitRepository, IRepository<User, long> lookup_userRepository, IRepository<SalesCompany, int> lookup_salesCompanyRepository, IRepository<SalesArea> salesAreaRepository, IRepository<SalesService> salesServiceRepository, IRepository<SalesVisitService> salesVisitServiceRepository, IRepository<SalesWeeklyPlanItem> salesWeeklyPlanItemRepository, IRepository<SalesTeam> salesTeamRepository, IRepository<SalesTeamMember> salesTeamMemberRepository, IRepository<SalesCompanyType> salesCompanyTypeRepository, IRepository<Currency> currencyRepository, IRepository<ApplicationReminder> reminderRepository, ISalesDataExcelExporter salesDataExcelExporter)
        {
            _salesVisitRepository = salesVisitRepository;
            _lookup_userRepository = lookup_userRepository;
            _lookup_salesCompanyRepository = lookup_salesCompanyRepository;
            _salesAreaRepository = salesAreaRepository;
            _salesServiceRepository = salesServiceRepository;
            _salesVisitServiceRepository = salesVisitServiceRepository;
            _salesWeeklyPlanItemRepository = salesWeeklyPlanItemRepository;
            _salesTeamRepository = salesTeamRepository;
            _salesTeamMemberRepository = salesTeamMemberRepository;
            _salesCompanyTypeRepository = salesCompanyTypeRepository;
            _currencyRepository = currencyRepository;
            _reminderRepository = reminderRepository;
            _salesDataExcelExporter = salesDataExcelExporter;
        }

        public async Task<PagedResultDto<GetSalesVisitForViewDto>> GetAll(GetAllSalesVisitsInput input)
        {

            // Role-based visibility: admin sees all, manager sees subordinates, sales person sees own
            List<long> visibleUserIds = null;
            try
            {
                var currentUserId = AbpSession.UserId;
                bool isAdmin = await PermissionChecker.IsGrantedAsync(AppPermissions.Pages_Administration);

                if (!isAdmin && currentUserId.HasValue)
                {
                    // Teams where current user is the manager
                    var managedTeamIds = await _salesTeamRepository.GetAll()
                        .Where(t => t.ManagerId == currentUserId.Value)
                        .Select(t => t.Id)
                        .ToListAsync();

                    if (managedTeamIds.Any())
                    {
                        // Manager: get all team member user IDs + self
                        visibleUserIds = await _salesTeamMemberRepository.GetAll()
                            .Where(m => managedTeamIds.Contains(m.SalesTeamId))
                            .Select(m => m.UserId)
                            .Distinct()
                            .ToListAsync();
                        if (!visibleUserIds.Contains(currentUserId.Value))
                            visibleUserIds.Add(currentUserId.Value);
                    }
                    else
                    {
                        // Sales person: see only own visits
                        visibleUserIds = new List<long> { currentUserId.Value };
                    }
                }
            }
            catch
            {
                // If role check fails, show all (fail-open)
                visibleUserIds = null;
            }

            var filteredSalesVisits = _salesVisitRepository.GetAll()
                        .Include(e => e.UserFk)
                        .Include(e => e.SalesCompanyFk)
                        .WhereIf(visibleUserIds != null, e => e.UserId.HasValue && visibleUserIds.Contains(e.UserId.Value))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Notes.Contains(input.Filter))
                        .WhereIf(input.MinVisitDateFilter != null, e => e.VisitDate >= input.MinVisitDateFilter)
                        .WhereIf(input.MaxVisitDateFilter != null, e => e.VisitDate <= input.MaxVisitDateFilter)
                        .WhereIf(input.MinVisitTypeFilter != null, e => e.VisitType >= input.MinVisitTypeFilter)
                        .WhereIf(input.MaxVisitTypeFilter != null, e => e.VisitType <= input.MaxVisitTypeFilter)
                        .WhereIf(input.MinOutcomeFilter != null, e => e.Outcome >= input.MinOutcomeFilter)
                        .WhereIf(input.MaxOutcomeFilter != null, e => e.Outcome <= input.MaxOutcomeFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.NotesFilter), e => e.Notes == input.NotesFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.SalesCompanyNameFilter), e => e.SalesCompanyFk != null && e.SalesCompanyFk.Name == input.SalesCompanyNameFilter)
                        .WhereIf(input.SalesCompanyIdFilter.HasValue, e => e.SalesCompanyId == input.SalesCompanyIdFilter.Value);

            // Materialize filtered visits for company-based grouping
            var allFilteredVisits = await (from o in filteredSalesVisits
                              join o1 in _lookup_userRepository.GetAll() on o.UserId equals o1.Id into j1
                              from s1 in j1.DefaultIfEmpty()
                              join o2 in _lookup_salesCompanyRepository.GetAll() on o.SalesCompanyId equals o2.Id into j2
                              from s2 in j2.DefaultIfEmpty()
                              select new
                              {
                                  o.VisitDate,
                                  o.VisitType,
                                  o.Outcome,
                                  o.Notes,
                                  Id = o.Id,
                                  o.ParentId,
                                  o.SalesCompanyId,
                                  o.UserId,
                                  UserName = s1 == null || s1.Name == null ? "" : (s1.Name + " " + (s1.Surname ?? "")).Trim(),
                                  SalesCompanyName = s2 == null || s2.Name == null ? "" : s2.Name.ToString(),
                                  CompanyPipelineStatus = s2 == null ? (int?)null : s2.PipelineStatus,
                                  InterestLevel = s2 == null ? (int?)null : s2.InterestLevel,
                                  LastVisitDate = s2 == null ? (DateTime?)null : s2.LastVisitDate
                              }).ToListAsync();

            // Group by company — pick latest visit per company
            var companyGroups = allFilteredVisits
                .Where(e => e.SalesCompanyId != null)
                .GroupBy(e => e.SalesCompanyId)
                .Select(g => {
                    var latest = g.OrderByDescending(v => v.VisitDate).First();
                    return new { Visit = latest, TotalVisitCount = g.Count() };
                })
                .ToList();

            // Visits with no company appear as standalone rows
            var noCompanyVisits = allFilteredVisits
                .Where(e => e.SalesCompanyId == null)
                .Select(v => new { Visit = v, TotalVisitCount = 1 })
                .ToList();

            var allRows = companyGroups.Concat(noCompanyVisits)
                .OrderByDescending(r => r.Visit.VisitDate)
                .ToList();

            var totalCount = allRows.Count;

            // Apply paging
            var dbList = allRows
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount)
                .ToList();

            // Batch load reminder counts for all visit IDs
            var visitIds = dbList.Select(v => v.Visit.Id).ToList();
            var reminderCounts = await _reminderRepository.GetAll()
                .Where(r => r.ModuleId == 16 && r.RecordId.HasValue && visitIds.Contains(r.RecordId.Value))
                .GroupBy(r => r.RecordId.Value)
                .Select(g => new { VisitId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.VisitId, x => x.Count);

            var results = new List<GetSalesVisitForViewDto>();

            foreach (var o in dbList)
            {
                var v = o.Visit;
                // Count open tasks from ActionsJson
                int openTaskCount = 0;
                var actionsJson = await _salesVisitRepository.GetAll()
                    .Where(sv => sv.Id == v.Id)
                    .Select(sv => sv.ActionsJson)
                    .FirstOrDefaultAsync();
                if (!string.IsNullOrEmpty(actionsJson))
                {
                    try
                    {
                        var actions = JsonConvert.DeserializeObject<System.Collections.Generic.List<dynamic>>(actionsJson);
                        if (actions != null)
                        {
                            openTaskCount = actions.Count(a => (int?)a.type == 1 && ((bool?)a.isCompleted != true));
                        }
                    }
                    catch { }
                }

                var res = new GetSalesVisitForViewDto()
                {
                    SalesVisit = new SalesVisitDto
                    {
                        VisitDate = v.VisitDate,
                        VisitType = v.VisitType,
                        Outcome = v.Outcome,
                        Notes = v.Notes,
                        Id = v.Id,
                        ParentId = v.ParentId,
                        SalesCompanyId = v.SalesCompanyId,
                        UserId = v.UserId,
                    },
                    UserName = v.UserName,
                    SalesCompanyName = v.SalesCompanyName,
                    ChildCount = o.TotalVisitCount - 1,
                    CompanyPipelineStatus = v.CompanyPipelineStatus,
                    InterestLevel = v.InterestLevel,
                    LastVisitDate = v.LastVisitDate,
                    OpenTaskCount = openTaskCount,
                    ReminderCount = reminderCounts.ContainsKey(v.Id) ? reminderCounts[v.Id] : 0
                };

                results.Add(res);
            }

            return new PagedResultDto<GetSalesVisitForViewDto>(
                totalCount,
                results
            );

        }

        [AbpAuthorize(AppPermissions.Pages_SalesVisits_Edit)]
        public async Task<GetSalesVisitForEditOutput> GetSalesVisitForEdit(EntityDto input)
        {
            var salesVisit = await _salesVisitRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetSalesVisitForEditOutput { SalesVisit = ObjectMapper.Map<CreateOrEditSalesVisitDto>(salesVisit) };

            if (output.SalesVisit.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.SalesVisit.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }

            if (output.SalesVisit.SalesCompanyId != null)
            {
                var _lookupSalesCompany = await _lookup_salesCompanyRepository.FirstOrDefaultAsync((int)output.SalesVisit.SalesCompanyId);
                output.SalesCompanyName = _lookupSalesCompany?.Name?.ToString();
            }

            output.SalesVisit.ServiceIds = await _salesVisitServiceRepository.GetAll()
                .Where(svs => svs.SalesVisitId == input.Id)
                .Select(svs => svs.SalesServiceId.Value)
                .ToListAsync();

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditSalesVisitDto input)
        {
            if (input.Id == null)
            {
                await Create(input);
            }
            else
            {
                await Update(input);
            }
        }

        /// <summary>
        /// Auto-calculate PipelineStatus from interest level.
        /// 0(Lost)/100(Won)/null → 1(Prospect), 5 → 2(Qualified Lead),
        /// 25/50 → 3(Active Opportunity), 75 → 4(Negotiation), 95 → 5(Verbal Commitment)
        /// </summary>
        private int GetPipelineStatusFromInterestLevel(int interestLevel)
        {
            switch (interestLevel)
            {
                case 5: return 2;   // Lead Qualification → Qualified Lead
                case 25: return 3;  // Low Interest → Active Opportunity
                case 50: return 3;  // Moderate Interest → Active Opportunity
                case 75: return 4;  // High Interest → Negotiation
                case 95: return 5;  // Committed → Verbal Commitment
                default: return 1;  // Lost(0)/Won(100)/null → Prospect
            }
        }

        /// <summary>
        /// Parse ServicesJson and compute max interest level and auto pipeline status.
        /// </summary>
        private void AutoCalcFromServicesJson(SalesVisit salesVisit, string servicesJson)
        {
            if (string.IsNullOrEmpty(servicesJson))
            {
                salesVisit.PipelineStatus = 1; // Prospect
                return;
            }

            try
            {
                var services = JsonConvert.DeserializeObject<List<ServiceItemJson>>(servicesJson);
                if (services == null || services.Count == 0)
                {
                    salesVisit.PipelineStatus = 1;
                    return;
                }

                // Find max interest level (most advanced in pipeline)
                int maxInterest = 0;
                int maxPipeline = 1;
                decimal totalEstimated = 0;

                foreach (var svc in services)
                {
                    var il = svc.InterestLevel ?? 0;
                    var ps = GetPipelineStatusFromInterestLevel(il);
                    if (ps > maxPipeline)
                    {
                        maxPipeline = ps;
                        maxInterest = il;
                    }
                    else if (ps == maxPipeline && il > maxInterest)
                    {
                        maxInterest = il;
                    }
                    if (svc.EstimatedValue.HasValue)
                        totalEstimated += svc.EstimatedValue.Value;
                }

                salesVisit.Outcome = maxInterest;
                salesVisit.PipelineStatus = maxPipeline;
                salesVisit.EstimatedValue = totalEstimated > 0 ? totalEstimated : (decimal?)null;
            }
            catch
            {
                salesVisit.PipelineStatus = 1;
            }
        }

        [AbpAuthorize(AppPermissions.Pages_SalesVisits_Create)]
        protected virtual async Task Create(CreateOrEditSalesVisitDto input)
        {
            var salesVisit = ObjectMapper.Map<SalesVisit>(input);

            if (AbpSession.TenantId != null)
            {
                salesVisit.TenantId = (int?)AbpSession.TenantId;
            }

            // Auto-calculate PipelineStatus & Outcome from ServicesJson
            AutoCalcFromServicesJson(salesVisit, input.ServicesJson);

            var visitId = await _salesVisitRepository.InsertAndGetIdAsync(salesVisit);

            // Also maintain junction table for backward compatibility
            if (input.ServiceIds != null && input.ServiceIds.Count > 0)
            {
                foreach (var serviceId in input.ServiceIds)
                {
                    await _salesVisitServiceRepository.InsertAsync(new SalesVisitService
                    {
                        SalesVisitId = visitId,
                        SalesServiceId = serviceId,
                        TenantId = AbpSession.TenantId
                    });
                }
            }

            // Auto-link: find matching planned item (same company, same date, not yet completed)
            if (salesVisit.SalesCompanyId.HasValue && salesVisit.VisitDate.HasValue)
            {
                var visitDate = salesVisit.VisitDate.Value.Date;
                var matchingPlanItem = await _salesWeeklyPlanItemRepository.GetAll()
                    .Where(i => i.SalesCompanyId == salesVisit.SalesCompanyId
                             && i.PlannedDate.HasValue && i.PlannedDate.Value.Date == visitDate
                             && !i.IsCompleted
                             && i.SalesVisitId == null)
                    .OrderBy(i => i.Id)
                    .FirstOrDefaultAsync();

                if (matchingPlanItem != null)
                {
                    matchingPlanItem.SalesVisitId = visitId;
                    matchingPlanItem.IsCompleted = true;
                }
            }

            // Auto-update company PipelineStatus, InterestLevel, LastVisitDate, and merge new contacts
            if (salesVisit.SalesCompanyId.HasValue)
            {
                var company = await _lookup_salesCompanyRepository.FirstOrDefaultAsync(salesVisit.SalesCompanyId.Value);
                if (company != null)
                {
                    company.LastVisitDate = salesVisit.VisitDate ?? DateTime.Now;

                    // Sync auto-calculated PipelineStatus to company
                    if (salesVisit.PipelineStatus.HasValue)
                    {
                        company.PipelineStatus = salesVisit.PipelineStatus.Value;
                    }

                    // Sync max Outcome → Company.InterestLevel
                    if (salesVisit.Outcome.HasValue)
                    {
                        company.InterestLevel = salesVisit.Outcome.Value;
                    }

                    // Merge new contacts from visit into company contacts
                    if (!string.IsNullOrEmpty(input.ContactsJson))
                    {
                        try
                        {
                            var visitContactsData = JsonConvert.DeserializeObject<dynamic>(input.ContactsJson);
                            var newContacts = visitContactsData?.contacts;
                            if (newContacts != null && newContacts.Count > 0)
                            {
                                // Parse existing company contacts
                                var companyContacts = new List<dynamic>();
                                if (!string.IsNullOrEmpty(company.ContactsJson))
                                {
                                    try
                                    {
                                        var existing = JsonConvert.DeserializeObject<List<dynamic>>(company.ContactsJson);
                                        if (existing != null) companyContacts = existing;
                                    }
                                    catch { }
                                }

                                // Append new contacts
                                foreach (var nc in newContacts)
                                {
                                    companyContacts.Add(nc);
                                }

                                company.ContactsJson = JsonConvert.SerializeObject(companyContacts);
                            }
                        }
                        catch { }
                    }
                }
            }
        }

        [AbpAuthorize(AppPermissions.Pages_SalesVisits_Edit)]
        protected virtual async Task Update(CreateOrEditSalesVisitDto input)
        {
            var salesVisit = await _salesVisitRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, salesVisit);

            // Auto-calculate PipelineStatus & Outcome from ServicesJson
            AutoCalcFromServicesJson(salesVisit, input.ServicesJson);

            // Remove existing service links and re-create
            var existingServices = await _salesVisitServiceRepository.GetAll()
                .Where(svs => svs.SalesVisitId == input.Id)
                .ToListAsync();

            foreach (var existing in existingServices)
            {
                await _salesVisitServiceRepository.DeleteAsync(existing);
            }

            if (input.ServiceIds != null && input.ServiceIds.Count > 0)
            {
                foreach (var serviceId in input.ServiceIds)
                {
                    await _salesVisitServiceRepository.InsertAsync(new SalesVisitService
                    {
                        SalesVisitId = (int)input.Id,
                        SalesServiceId = serviceId,
                        TenantId = AbpSession.TenantId
                    });
                }
            }

            // Auto-update company PipelineStatus, InterestLevel, and LastVisitDate
            if (input.SalesCompanyId.HasValue)
            {
                var company = await _lookup_salesCompanyRepository.FirstOrDefaultAsync(input.SalesCompanyId.Value);
                if (company != null)
                {
                    company.LastVisitDate = salesVisit.VisitDate ?? DateTime.Now;

                    // Sync auto-calculated PipelineStatus to company
                    if (salesVisit.PipelineStatus.HasValue)
                    {
                        company.PipelineStatus = salesVisit.PipelineStatus.Value;
                    }

                    // Sync max Outcome → Company.InterestLevel
                    if (salesVisit.Outcome.HasValue)
                    {
                        company.InterestLevel = salesVisit.Outcome.Value;
                    }
                }
            }
        }

        [AbpAuthorize(AppPermissions.Pages_SalesVisits_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _salesVisitRepository.DeleteAsync(input.Id);
        }
        [AbpAuthorize(AppPermissions.Pages_SalesVisits)]
        public async Task<List<SalesVisitUserLookupTableDto>> GetAllUserForTableDropdown()
        {
            return await _lookup_userRepository.GetAll()
                .Select(user => new SalesVisitUserLookupTableDto
                {
                    Id = user.Id,
                    DisplayName = user == null || user.Name == null ? "" : user.Name.ToString()
                }).ToListAsync();
        }

        [AbpAuthorize(AppPermissions.Pages_SalesVisits)]
        public async Task<List<SalesVisitSalesCompanyLookupTableDto>> GetAllSalesCompanyForTableDropdown()
        {
            return await _lookup_salesCompanyRepository.GetAll()
                .Select(salesCompany => new SalesVisitSalesCompanyLookupTableDto
                {
                    Id = salesCompany.Id,
                    DisplayName = salesCompany == null || salesCompany.Name == null ? "" : salesCompany.Name.ToString()
                }).ToListAsync();
        }
        public async Task<List<SalesVisitSalesCompanyLookupTableDto>> GetCompaniesByArea(int areaId)
        {
            return await _lookup_salesCompanyRepository.GetAll()
                .Where(c => c.IsActive && c.SalesAreaId == areaId)
                .Select(c => new SalesVisitSalesCompanyLookupTableDto
                {
                    Id = c.Id,
                    DisplayName = c.Name ?? ""
                })
                .OrderBy(c => c.DisplayName)
                .ToListAsync();
        }

        public async Task<CompanyContactDetailsDto> GetCompanyContactDetails(int companyId)
        {
            var company = await _lookup_salesCompanyRepository.FirstOrDefaultAsync(companyId);
            if (company == null) return null;

            // Get latest visit's ServicesJson for this company
            var latestVisit = await _salesVisitRepository.GetAll()
                .Where(v => v.SalesCompanyId == companyId && !string.IsNullOrEmpty(v.ServicesJson))
                .OrderByDescending(v => v.VisitDate)
                .FirstOrDefaultAsync();

            return new CompanyContactDetailsDto
            {
                Id = company.Id,
                Name = company.Name,
                WebAddress = company.WebAddress,
                ContactsJson = company.ContactsJson,
                ContactPerson = company.ContactPerson,
                Phone = company.Phone,
                Email = company.Email,
                PipelineStatus = company.PipelineStatus,
                LatestServicesJson = latestVisit?.ServicesJson
            };
        }

        public async Task<List<SalesAreaDto>> GetAllSalesAreaForTableDropdown()
        {
            return await _salesAreaRepository.GetAll()
               .Select(salesArea => new SalesAreaDto
               {
                   Id = salesArea.Id,
                   Name =  salesArea.Name
               }).ToListAsync();
        }
        public async Task<List<SalesVisitDto>> GetAllVisitTypeForTableDropdown()
        {
            return await _salesVisitRepository.GetAll()
               .Select(vt => new SalesVisitDto
               {
                   Id = vt.Id,
                   VisitType = vt.VisitType,
               }).ToListAsync();
        }
        public async Task<List<SalesServiceDto>> GetAllSaleServicesForTableDropdown()
        {
            return await _salesServiceRepository.GetAll()
               .Select(s => new SalesServiceDto
               {
                   Id = s.Id,
                   Name = s.Name,
               }).ToListAsync();
        }
        public async Task<List<GetSalesVisitForViewDto>> GetChildVisits(int parentId)
        {
            var childVisits = from o in _salesVisitRepository.GetAll().Where(e => e.ParentId == parentId)
                              join o1 in _lookup_userRepository.GetAll() on o.UserId equals o1.Id into j1
                              from s1 in j1.DefaultIfEmpty()
                              join o2 in _lookup_salesCompanyRepository.GetAll() on o.SalesCompanyId equals o2.Id into j2
                              from s2 in j2.DefaultIfEmpty()
                              orderby o.VisitDate descending
                              select new
                              {
                                  o.VisitDate,
                                  o.VisitType,
                                  o.Outcome,
                                  o.Notes,
                                  Id = o.Id,
                                  o.ParentId,
                                  o.SalesCompanyId,
                                  UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString(),
                                  SalesCompanyName = s2 == null || s2.Name == null ? "" : s2.Name.ToString()
                              };

            var dbList = await childVisits.ToListAsync();
            return dbList.Select(o => new GetSalesVisitForViewDto
            {
                SalesVisit = new SalesVisitDto
                {
                    VisitDate = o.VisitDate,
                    VisitType = o.VisitType,
                    Outcome = o.Outcome,
                    Notes = o.Notes,
                    Id = o.Id,
                    ParentId = o.ParentId,
                    SalesCompanyId = o.SalesCompanyId,
                },
                UserName = o.UserName,
                SalesCompanyName = o.SalesCompanyName
            }).ToList();
        }

        public async Task<List<GetSalesVisitForViewDto>> GetVisitsByCompany(int companyId)
        {
            // Role-based visibility
            List<long> visibleUserIds = null;
            try
            {
                var currentUserId = AbpSession.UserId;
                bool isAdmin = await PermissionChecker.IsGrantedAsync(AppPermissions.Pages_Administration);

                if (!isAdmin && currentUserId.HasValue)
                {
                    var managedTeamIds = await _salesTeamRepository.GetAll()
                        .Where(t => t.ManagerId == currentUserId.Value)
                        .Select(t => t.Id)
                        .ToListAsync();

                    if (managedTeamIds.Any())
                    {
                        visibleUserIds = await _salesTeamMemberRepository.GetAll()
                            .Where(m => managedTeamIds.Contains(m.SalesTeamId))
                            .Select(m => m.UserId)
                            .Distinct()
                            .ToListAsync();
                        if (!visibleUserIds.Contains(currentUserId.Value))
                            visibleUserIds.Add(currentUserId.Value);
                    }
                    else
                    {
                        visibleUserIds = new List<long> { currentUserId.Value };
                    }
                }
            }
            catch { visibleUserIds = null; }

            var companyVisits = from o in _salesVisitRepository.GetAll()
                                    .Where(e => e.SalesCompanyId == companyId)
                                    .WhereIf(visibleUserIds != null, e => e.UserId.HasValue && visibleUserIds.Contains(e.UserId.Value))
                                join o1 in _lookup_userRepository.GetAll() on o.CreatorUserId equals o1.Id into j1
                                from s1 in j1.DefaultIfEmpty()
                                orderby o.VisitDate descending
                                select new
                                {
                                    o.VisitDate,
                                    o.VisitType,
                                    o.Outcome,
                                    o.PipelineStatus,
                                    o.Notes,
                                    Id = o.Id,
                                    o.ParentId,
                                    o.SalesCompanyId,
                                    o.UserId,
                                    UserName = s1 == null || s1.Name == null ? "" : (s1.Name + " " + (s1.Surname ?? "")).Trim()
                                };

            var dbList = await companyVisits.ToListAsync();
            return dbList.Select(o => new GetSalesVisitForViewDto
            {
                SalesVisit = new SalesVisitDto
                {
                    VisitDate = o.VisitDate,
                    VisitType = o.VisitType,
                    Outcome = o.Outcome,
                    PipelineStatus = o.PipelineStatus,
                    Notes = o.Notes,
                    Id = o.Id,
                    ParentId = o.ParentId,
                    SalesCompanyId = o.SalesCompanyId,
                    UserId = o.UserId,
                },
                UserName = o.UserName
            }).ToList();
        }

        public async Task<int?> GetVisitIdByCompanyAndDate(int salesCompanyId, string visitDate)
        {
            if (!DateTime.TryParse(visitDate, out var parsedDate))
                return null;

            var visit = await _salesVisitRepository.GetAll()
                .Where(v => v.SalesCompanyId == salesCompanyId && v.VisitDate.HasValue
                    && v.VisitDate.Value.Date == parsedDate.Date)
                .OrderByDescending(v => v.VisitDate)
                .FirstOrDefaultAsync();

            return visit?.Id;
        }

        public async Task<List<PendingActionItemDto>> GetPendingActions()
        {
            var currentUserId = AbpSession.UserId;
            if (!currentUserId.HasValue) return new List<PendingActionItemDto>();

            var cutoffDate = DateTime.Now.AddDays(-90);
            var visits = await _salesVisitRepository.GetAll()
                .Include(v => v.SalesCompanyFk)
                .Where(v => v.CreatorUserId == currentUserId.Value
                    && v.ActionsJson != null && v.ActionsJson != ""
                    && v.VisitDate >= cutoffDate)
                .ToListAsync();

            var result = new List<PendingActionItemDto>();
            var today = DateTime.Today;

            foreach (var visit in visits)
            {
                List<ActionItem> actions;
                try { actions = JsonConvert.DeserializeObject<List<ActionItem>>(visit.ActionsJson); }
                catch { continue; }
                if (actions == null) continue;

                for (int i = 0; i < actions.Count; i++)
                {
                    var a = actions[i];
                    // Check both new (isCompleted) and old (done) format
                    if (a.isCompleted || a.done) continue;

                    string status = "upcoming";
                    if (!string.IsNullOrEmpty(a.due))
                    {
                        if (DateTime.TryParse(a.due, out var dueDate))
                        {
                            if (dueDate.Date < today) status = "overdue";
                            else if (dueDate.Date == today) status = "today";
                        }
                    }

                    // Use new text field, fall back to old desc field
                    var description = !string.IsNullOrEmpty(a.text) ? a.text : a.desc;

                    result.Add(new PendingActionItemDto
                    {
                        SalesVisitId = visit.Id,
                        ActionIndex = i,
                        ActionType = a.type,
                        ActionCategory = a.cat,
                        Description = description,
                        DueDate = a.due,
                        IsCompleted = false,
                        CompanyName = visit.SalesCompanyFk?.Name,
                        SalesCompanyId = visit.SalesCompanyId,
                        VisitDate = visit.VisitDate,
                        Status = status
                    });
                }
            }

            return result.OrderBy(r => r.Status == "overdue" ? 0 : r.Status == "today" ? 1 : 2)
                         .ThenBy(r => r.DueDate)
                         .ToList();
        }

        public async Task MarkActionCompleted(MarkActionCompletedInput input)
        {
            var visit = await _salesVisitRepository.FirstOrDefaultAsync(input.SalesVisitId);
            if (visit == null || string.IsNullOrEmpty(visit.ActionsJson)) return;

            List<ActionItem> actions;
            try { actions = JsonConvert.DeserializeObject<List<ActionItem>>(visit.ActionsJson); }
            catch { return; }

            if (input.ActionIndex < 0 || input.ActionIndex >= actions.Count) return;

            actions[input.ActionIndex].done = true;
            actions[input.ActionIndex].doneDate = DateTime.Now.ToString("yyyy-MM-dd");
            actions[input.ActionIndex].isCompleted = true;
            actions[input.ActionIndex].completedAt = DateTime.Now.ToString("o");
            actions[input.ActionIndex].completedBy = AbpSession.UserId;
            visit.ActionsJson = JsonConvert.SerializeObject(actions);
        }

        // Internal helper class matching JSON structure (supports both old and new format)
        private class ActionItem
        {
            public int type { get; set; }
            // New format fields
            public string text { get; set; }
            public bool isCompleted { get; set; }
            public string completedAt { get; set; }
            public long? completedBy { get; set; }
            public string createdAt { get; set; }
            public long? createdBy { get; set; }
            // Old format fields (backward compat)
            public int cat { get; set; }
            public string desc { get; set; }
            public string due { get; set; }
            public bool done { get; set; }
            public string doneDate { get; set; }
        }

        public async Task<FileDto> GetSalesDataToExcel()
        {
            var companies = await _lookup_salesCompanyRepository.GetAll()
                .Include(c => c.SalesAreaFk)
                .Include(c => c.SalesCompanyTypeFk)
                .ToListAsync();

            var areas = await _salesAreaRepository.GetAll().ToListAsync();
            var teams = await _salesTeamRepository.GetAll()
                .Include(t => t.SalesAreaFk)
                .Include(t => t.ManagerFk)
                .ToListAsync();
            var services = await _salesServiceRepository.GetAll().ToListAsync();
            var companyTypes = await _salesCompanyTypeRepository.GetAll().ToListAsync();
            var visits = await _salesVisitRepository.GetAll()
                .Include(v => v.SalesCompanyFk)
                .Include(v => v.UserFk)
                .ToListAsync();

            var data = new Dtos.SalesExportDataDto
            {
                Companies = companies.Select(c => new Dtos.SalesCompanyExportDto
                {
                    Name = c.Name,
                    Address = c.Address,
                    ContactPerson = c.ContactPerson,
                    Designation = c.Designation,
                    Phone = c.Phone,
                    Email = c.Email,
                    InterestLevel = c.InterestLevel,
                    Latitude = c.Latitude,
                    Longitude = c.Longitude,
                    Notes = c.Notes,
                    WebAddress = c.WebAddress,
                    IsActive = c.IsActive,
                    AreaName = c.SalesAreaFk?.Name,
                    TypeName = c.SalesCompanyTypeFk?.Name
                }).ToList(),
                Areas = areas.Select(a => new Dtos.SalesAreaExportDto
                {
                    Name = a.Name,
                    Description = a.Description,
                    IsActive = a.IsActive
                }).ToList(),
                Teams = teams.Select(t => new Dtos.SalesTeamExportDto
                {
                    Name = t.Name,
                    Description = t.Description,
                    IsActive = t.IsActive,
                    IsTeam = t.IsTeam,
                    AreaName = t.SalesAreaFk?.Name,
                    ManagerName = t.ManagerFk?.FullName
                }).ToList(),
                Services = services.Select(s => new Dtos.SalesServiceExportDto
                {
                    Name = s.Name,
                    Category = s.Category,
                    Description = s.Description,
                    IsActive = s.IsActive
                }).ToList(),
                CompanyTypes = companyTypes.Select(ct => new Dtos.SalesCompanyTypeExportDto
                {
                    Name = ct.Name,
                    Description = ct.Description,
                    IsActive = ct.IsActive
                }).ToList(),
                Visits = visits.Select(v => new Dtos.SalesVisitExportDto
                {
                    VisitDate = v.VisitDate,
                    CompanyName = v.SalesCompanyFk?.Name,
                    VisitType = v.VisitType,
                    Outcome = v.Outcome,
                    Notes = v.Notes,
                    SalesPersonName = v.UserFk?.FullName
                }).ToList()
            };

            return _salesDataExcelExporter.ExportAll(data);
        }

        public async Task<List<CurrencyDto>> GetAllCurrenciesForDropdown()
        {
            using (CurrentUnitOfWork.DisableFilter(Abp.Domain.Uow.AbpDataFilters.MayHaveTenant))
            {
                return await _currencyRepository.GetAll()
                    .Select(c => new CurrencyDto
                    {
                        Id = c.Id,
                        Country = c.Country,
                        CurrencyName = c.CurrencyName,
                        Code = c.Code,
                        Symbol = c.Symbol
                    })
                    .OrderBy(c => c.Code)
                    .ToListAsync();
            }
        }

        //public async Task<SalesVisitDto> GetSalesVisit(int id)
        //{
        //    var visit = await _salesVisitRepository.GetAll()
        //        .Include(v => v.User)
        //        .Include(v => v.SalesCompany)
        //        .ThenInclude(c => c.SalesArea)
        //        .Include(v => v.SalesVisitServices)
        //        .ThenInclude(vs => vs.SalesService)
        //        .FirstOrDefaultAsync(v => v.Id == id);

        //    if (visit == null)
        //    {
        //        throw new Abp.UI.UserFriendlyException("Sales visit not found");
        //    }

        //    return new SalesVisitDto
        //    {
        //        Id = visit.Id,
        //        VisitDate = visit.VisitDate,
        //        SalesUserId = (int)visit.UserId,
        //        SalesUserName = visit?.User?.FullName,
        //        SalesCompanyId = visit.SalesCompanyId,
        //        SalesCompanyName = visit.SalesCompany?.Name,
        //        SalesAreaName = visit.SalesCompany?.SalesArea?.Name,
        //        VisitType = visit.VisitType,
        //        Outcome = visit.Outcome,
        //        OutcomeText = GetOutcomeText(visit.Outcome),
        //        Notes = visit.Notes,
        //        Services = visit.SalesVisitServices?.Select(vs => new SalesServiceDto
        //        {
        //            Id = vs.SalesService.Id,
        //            Name = vs.SalesService.Name,
        //            Category = vs.SalesService.Category,
        //            IsActive = vs.SalesService.IsActive
        //        }).ToList() ?? new List<SalesServiceDto>(),
        //        ServiceIds = visit.SalesVisitServices?.Select(vs => vs.SalesServiceId).ToList() ?? new List<int>(),
        //        // CreationTime = visit.CreationTime,
        //        // CreatorUserId = visit.CreatorUserId,
        //        // LastModificationTime = visit.LastModificationTime,
        //        // LastModifierUserId = visit.LastModifierUserId
        //    };
        //}

    }
}