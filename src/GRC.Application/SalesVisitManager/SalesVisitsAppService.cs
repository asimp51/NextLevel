using GRC.Authorization.Users;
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
        public SalesVisitsAppService(IRepository<SalesVisit> salesVisitRepository, IRepository<User, long> lookup_userRepository, IRepository<SalesCompany, int> lookup_salesCompanyRepository, IRepository<SalesArea> salesAreaRepository, IRepository<SalesService> salesServiceRepository, IRepository<SalesVisitService> salesVisitServiceRepository, IRepository<SalesWeeklyPlanItem> salesWeeklyPlanItemRepository)
        {
            _salesVisitRepository = salesVisitRepository;
            _lookup_userRepository = lookup_userRepository;
            _lookup_salesCompanyRepository = lookup_salesCompanyRepository;
            _salesAreaRepository = salesAreaRepository;
            _salesServiceRepository = salesServiceRepository;
            _salesVisitServiceRepository = salesVisitServiceRepository;
            _salesWeeklyPlanItemRepository = salesWeeklyPlanItemRepository;
        }

        public async Task<PagedResultDto<GetSalesVisitForViewDto>> GetAll(GetAllSalesVisitsInput input)
        {

            var filteredSalesVisits = _salesVisitRepository.GetAll()
                        .Include(e => e.UserFk)
                        .Include(e => e.SalesCompanyFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Notes.Contains(input.Filter))
                        .WhereIf(input.MinVisitDateFilter != null, e => e.VisitDate >= input.MinVisitDateFilter)
                        .WhereIf(input.MaxVisitDateFilter != null, e => e.VisitDate <= input.MaxVisitDateFilter)
                        .WhereIf(input.MinVisitTypeFilter != null, e => e.VisitType >= input.MinVisitTypeFilter)
                        .WhereIf(input.MaxVisitTypeFilter != null, e => e.VisitType <= input.MaxVisitTypeFilter)
                        .WhereIf(input.MinOutcomeFilter != null, e => e.Outcome >= input.MinOutcomeFilter)
                        .WhereIf(input.MaxOutcomeFilter != null, e => e.Outcome <= input.MaxOutcomeFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.NotesFilter), e => e.Notes == input.NotesFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.SalesCompanyNameFilter), e => e.SalesCompanyFk != null && e.SalesCompanyFk.Name == input.SalesCompanyNameFilter);

            var pagedAndFilteredSalesVisits = filteredSalesVisits
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var salesVisits = from o in pagedAndFilteredSalesVisits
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
                                  UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString(),
                                  SalesCompanyName = s2 == null || s2.Name == null ? "" : s2.Name.ToString()
                              };

            var totalCount = await filteredSalesVisits.CountAsync();

            var dbList = await salesVisits.ToListAsync();
            var results = new List<GetSalesVisitForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetSalesVisitForViewDto()
                {
                    SalesVisit = new SalesVisitDto
                    {

                        VisitDate = o.VisitDate,
                        VisitType = o.VisitType,
                        Outcome = o.Outcome,
                        Notes = o.Notes,
                        Id = o.Id,
                    },
                    UserName = o.UserName,
                    SalesCompanyName = o.SalesCompanyName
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

        [AbpAuthorize(AppPermissions.Pages_SalesVisits_Create)]
        protected virtual async Task Create(CreateOrEditSalesVisitDto input)
        {
            var salesVisit = ObjectMapper.Map<SalesVisit>(input);

            if (AbpSession.TenantId != null)
            {
                salesVisit.TenantId = (int?)AbpSession.TenantId;
            }

            var visitId = await _salesVisitRepository.InsertAndGetIdAsync(salesVisit);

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
        }

        [AbpAuthorize(AppPermissions.Pages_SalesVisits_Edit)]
        protected virtual async Task Update(CreateOrEditSalesVisitDto input)
        {
            var salesVisit = await _salesVisitRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, salesVisit);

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