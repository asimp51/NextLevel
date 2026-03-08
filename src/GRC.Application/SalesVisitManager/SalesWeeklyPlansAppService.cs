using GRC.Authorization.Users;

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
using Newtonsoft.Json;
using Abp.Net.Mail;
using System.Net.Mail;

namespace GRC.SalesVisitManager
{
    [AbpAuthorize(AppPermissions.Pages_SalesWeeklyPlans)]
    public class SalesWeeklyPlansAppService : GRCAppServiceBase, ISalesWeeklyPlansAppService
    {
        private readonly IRepository<SalesWeeklyPlan> _salesWeeklyPlanRepository;
        private readonly IRepository<User, long> _lookup_userRepository;
        private readonly IRepository<SalesArea> _salesAreaRepository;
        private readonly IRepository<SalesCompanyType> _salesCompanyTypeRepository;
        private readonly IRepository<SalesTeam> _salesTeamRepository;
        private readonly IRepository<SalesTeamMember> _salesTeamMemberRepository;
        private readonly IRepository<SalesCompany> _salesCompanyRepository;
        private readonly IRepository<SalesWeeklyPlanItem> _salesWeeklyPlanItemRepository;
        private readonly IRepository<SalesVisit> _salesVisitRepository;
        private readonly IEmailSender _emailSender;

        public SalesWeeklyPlansAppService(
            IRepository<SalesWeeklyPlan> salesWeeklyPlanRepository,
            IRepository<User, long> lookup_userRepository,
            IRepository<SalesArea> salesAreaRepository,
            IRepository<SalesCompanyType> salesCompanyTypeRepository,
            IRepository<SalesTeam> salesTeamRepository,
            IRepository<SalesTeamMember> salesTeamMemberRepository,
            IRepository<SalesCompany> salesCompanyRepository,
            IRepository<SalesWeeklyPlanItem> salesWeeklyPlanItemRepository,
            IRepository<SalesVisit> salesVisitRepository,
            IEmailSender emailSender)
        {
            _salesWeeklyPlanRepository = salesWeeklyPlanRepository;
            _lookup_userRepository = lookup_userRepository;
            _salesAreaRepository = salesAreaRepository;
            _salesCompanyTypeRepository = salesCompanyTypeRepository;
            _salesTeamRepository = salesTeamRepository;
            _salesTeamMemberRepository = salesTeamMemberRepository;
            _salesCompanyRepository = salesCompanyRepository;
            _salesWeeklyPlanItemRepository = salesWeeklyPlanItemRepository;
            _salesVisitRepository = salesVisitRepository;
            _emailSender = emailSender;
        }

        public async Task<PagedResultDto<GetSalesWeeklyPlanForViewDto>> GetAll(GetAllSalesWeeklyPlansInput input)
        {

            var filteredSalesWeeklyPlans = _salesWeeklyPlanRepository.GetAll()
                        .Include(e => e.UserFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Notes.Contains(input.Filter))
                        .WhereIf(input.MinStartDateFilter != null, e => e.StartDate >= input.MinStartDateFilter)
                        .WhereIf(input.MaxStartDateFilter != null, e => e.StartDate <= input.MaxStartDateFilter)
                        .WhereIf(input.MinEndDateFilter != null, e => e.EndDate >= input.MinEndDateFilter)
                        .WhereIf(input.MaxEndDateFilter != null, e => e.EndDate <= input.MaxEndDateFilter)
                        .WhereIf(input.MinDailyVisitTargetFilter != null, e => e.DailyVisitTarget >= input.MinDailyVisitTargetFilter)
                        .WhereIf(input.MaxDailyVisitTargetFilter != null, e => e.DailyVisitTarget <= input.MaxDailyVisitTargetFilter)
                        .WhereIf(input.MinNewVisitRatioFilter != null, e => e.NewVisitRatio >= input.MinNewVisitRatioFilter)
                        .WhereIf(input.MaxNewVisitRatioFilter != null, e => e.NewVisitRatio <= input.MaxNewVisitRatioFilter)
                        .WhereIf(input.OptimizeRouteFilter.HasValue && input.OptimizeRouteFilter > -1, e => (input.OptimizeRouteFilter == 1 && e.OptimizeRoute) || (input.OptimizeRouteFilter == 0 && !e.OptimizeRoute))
                        .WhereIf(input.MinStatusFilter != null, e => e.Status >= input.MinStatusFilter)
                        .WhereIf(input.MaxStatusFilter != null, e => e.Status <= input.MaxStatusFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.NotesFilter), e => e.Notes == input.NotesFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter);

            var pagedAndFilteredSalesWeeklyPlans = filteredSalesWeeklyPlans
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var salesWeeklyPlans = from o in pagedAndFilteredSalesWeeklyPlans
                                   join o1 in _lookup_userRepository.GetAll() on o.UserId equals o1.Id into j1
                                   from s1 in j1.DefaultIfEmpty()

                                   join o2 in _salesTeamRepository.GetAll() on o.SalesTeamId equals o2.Id into j2
                                   from s2 in j2.DefaultIfEmpty()

                                   select new
                                   {

                                       o.StartDate,
                                       o.EndDate,
                                       o.DailyVisitTarget,
                                       o.NewVisitRatio,
                                       o.OptimizeRoute,
                                       o.Status,
                                       o.Notes,
                                       o.PlanName,
                                       o.FilterContext,
                                       o.SalesTeamId,
                                       o.UserId,
                                       Id = o.Id,
                                       UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString(),
                                       TeamName = s2 == null || s2.Name == null ? "" : s2.Name.ToString(),
                                       ItemCount = _salesWeeklyPlanItemRepository.GetAll().Count(i => i.SalesWeeklyPlanId == o.Id)
                                   };

            var totalCount = await filteredSalesWeeklyPlans.CountAsync();

            var dbList = await salesWeeklyPlans.ToListAsync();
            var results = new List<GetSalesWeeklyPlanForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetSalesWeeklyPlanForViewDto()
                {
                    SalesWeeklyPlan = new SalesWeeklyPlanDto
                    {

                        StartDate = o.StartDate,
                        EndDate = o.EndDate,
                        DailyVisitTarget = o.DailyVisitTarget,
                        NewVisitRatio = o.NewVisitRatio,
                        OptimizeRoute = o.OptimizeRoute,
                        Status = o.Status,
                        Notes = o.Notes,
                        PlanName = o.PlanName,
                        FilterContext = o.FilterContext,
                        SalesTeamId = o.SalesTeamId,
                        UserId = o.UserId,
                        Id = o.Id,
                    },
                    UserName = o.UserName,
                    TeamName = o.TeamName,
                    ItemCount = o.ItemCount
                };

                results.Add(res);
            }

            return new PagedResultDto<GetSalesWeeklyPlanForViewDto>(
                totalCount,
                results
            );

        }

        [AbpAuthorize(AppPermissions.Pages_SalesWeeklyPlans_Edit)]
        public async Task<GetSalesWeeklyPlanForEditOutput> GetSalesWeeklyPlanForEdit(EntityDto input)
        {
            var salesWeeklyPlan = await _salesWeeklyPlanRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetSalesWeeklyPlanForEditOutput { SalesWeeklyPlan = ObjectMapper.Map<CreateOrEditSalesWeeklyPlanDto>(salesWeeklyPlan) };

            if (output.SalesWeeklyPlan.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.SalesWeeklyPlan.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditSalesWeeklyPlanDto input)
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

        [AbpAuthorize(AppPermissions.Pages_SalesWeeklyPlans_Create)]
        protected virtual async Task Create(CreateOrEditSalesWeeklyPlanDto input)
        {
            var salesWeeklyPlan = ObjectMapper.Map<SalesWeeklyPlan>(input);

            if (AbpSession.TenantId != null)
            {
                salesWeeklyPlan.TenantId = (int?)AbpSession.TenantId;
            }

            await _salesWeeklyPlanRepository.InsertAsync(salesWeeklyPlan);

        }

        [AbpAuthorize(AppPermissions.Pages_SalesWeeklyPlans_Edit)]
        protected virtual async Task Update(CreateOrEditSalesWeeklyPlanDto input)
        {
            var salesWeeklyPlan = await _salesWeeklyPlanRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, salesWeeklyPlan);

        }

        [AbpAuthorize(AppPermissions.Pages_SalesWeeklyPlans_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _salesWeeklyPlanRepository.DeleteAsync(input.Id);
        }
        [AbpAuthorize(AppPermissions.Pages_SalesWeeklyPlans)]
        public async Task<List<SalesWeeklyPlanUserLookupTableDto>> GetAllUserForTableDropdown()
        {
            return await _lookup_userRepository.GetAll()
                .Select(user => new SalesWeeklyPlanUserLookupTableDto
                {
                    Id = user.Id,
                    DisplayName = user == null || user.Name == null ? "" : user.Name.ToString()
                }).ToListAsync();
        }
        public async Task<List<SalesAreaDto>> GetAllSalesAreaForTableDropdown()
        {
            return await _salesAreaRepository.GetAll()
               .Select(salesArea => new SalesAreaDto
               {
                   Id = salesArea.Id,
                   Name = salesArea.Name
               }).ToListAsync();
        }
        public async Task<List<SalesCompanyTypeDto>> GetAllSalesCompanyTypeForTableDropdown()
        {
            return await _salesCompanyTypeRepository.GetAll()
               .Select(salesArea => new SalesCompanyTypeDto
               {
                   Id = salesArea.Id,
                   Name = salesArea.Name
               }).ToListAsync();
        }

        // ── Cascading filter methods for Weekly Plan page ──

        /// <summary>
        /// Get all individuals (IsTeam=false) for "Plan by Sales Person" radio
        /// </summary>
        public async Task<List<SalesTeamLookupDto>> GetSalesPersonsDropdown()
        {
            return await _salesTeamRepository.GetAll()
                .Where(t => !t.IsTeam)
                .Select(t => new SalesTeamLookupDto
                {
                    Id = t.Id,
                    DisplayName = t.Name,
                    SalesAreaId = t.SalesAreaId,
                    UserId = t.ManagerId
                }).ToListAsync();
        }

        /// <summary>
        /// Get all teams (IsTeam=true) for "Plan by Sales Team" radio
        /// </summary>
        public async Task<List<SalesTeamLookupDto>> GetSalesTeamsDropdown()
        {
            return await _salesTeamRepository.GetAll()
                .Where(t => t.IsTeam)
                .Select(t => new SalesTeamLookupDto
                {
                    Id = t.Id,
                    DisplayName = t.Name,
                    SalesAreaId = t.SalesAreaId,
                    UserId = t.ManagerId
                }).ToListAsync();
        }

        /// <summary>
        /// Get all individuals + teams for "Plan Responsible Person/Team" dropdown
        /// </summary>
        public async Task<List<SalesTeamLookupDto>> GetAllSalesTeamsDropdown()
        {
            return await _salesTeamRepository.GetAll()
                .Select(t => new SalesTeamLookupDto
                {
                    Id = t.Id,
                    DisplayName = t.Name,
                    IsTeam = t.IsTeam,
                    SalesAreaId = t.SalesAreaId,
                    UserId = t.ManagerId
                }).ToListAsync();
        }

        /// <summary>
        /// Get team members when a team is selected
        /// </summary>
        public async Task<List<SalesWeeklyPlanUserLookupTableDto>> GetTeamMembers(int salesTeamId)
        {
            return await _salesTeamMemberRepository.GetAll()
                .Include(m => m.UserFk)
                .Where(m => m.SalesTeamId == salesTeamId)
                .Select(m => new SalesWeeklyPlanUserLookupTableDto
                {
                    Id = m.UserId,
                    DisplayName = m.UserFk != null ? m.UserFk.Name + " " + m.UserFk.Surname : ""
                }).ToListAsync();
        }

        /// <summary>
        /// Filter (a)/(b): Get areas by person or team - supports multi-area via Description field
        /// </summary>
        public async Task<List<SalesAreaDto>> GetAreasBySalesTeam(int salesTeamId)
        {
            var team = await _salesTeamRepository.FirstOrDefaultAsync(salesTeamId);
            if (team == null)
                return new List<SalesAreaDto>();

            // Parse multi-area IDs from Description (comma-separated)
            var areaIds = new List<int>();
            if (!string.IsNullOrWhiteSpace(team.Description))
            {
                foreach (var part in team.Description.Split(','))
                {
                    if (int.TryParse(part.Trim(), out int areaId))
                        areaIds.Add(areaId);
                }
            }

            // Fallback to single SalesAreaId if Description is empty
            if (areaIds.Count == 0 && team.SalesAreaId.HasValue)
                areaIds.Add(team.SalesAreaId.Value);

            if (areaIds.Count == 0)
                return new List<SalesAreaDto>();

            // ABP auto-filters IsDeleted, so only non-deleted areas are returned
            return await _salesAreaRepository.GetAll()
                .Where(a => areaIds.Contains(a.Id))
                .Select(a => new SalesAreaDto { Id = a.Id, Name = a.Name })
                .ToListAsync();
        }

        /// <summary>
        /// Helper: validates area IDs against live (non-deleted) areas.
        /// Filters out any IDs referencing soft-deleted SalesAreas.
        /// </summary>
        private async Task<List<int>> FilterActiveAreaIds(List<int> areaIds)
        {
            if (areaIds == null || areaIds.Count == 0)
                return new List<int>();

            // _salesAreaRepository.GetAll() auto-filters IsDeleted via ABP
            return await _salesAreaRepository.GetAll()
                .Where(a => areaIds.Contains(a.Id))
                .Select(a => a.Id)
                .ToListAsync();
        }

        private async Task<List<int>> GetTeamAreaIds(int salesTeamId)
        {
            var team = await _salesTeamRepository.FirstOrDefaultAsync(salesTeamId);
            if (team == null) return new List<int>();

            var teamAreaIds = new List<int>();
            if (!string.IsNullOrWhiteSpace(team.Description))
            {
                foreach (var part in team.Description.Split(','))
                {
                    if (int.TryParse(part.Trim(), out int areaId))
                        teamAreaIds.Add(areaId);
                }
            }
            if (teamAreaIds.Count == 0 && team.SalesAreaId.HasValue)
                teamAreaIds.Add(team.SalesAreaId.Value);

            return await FilterActiveAreaIds(teamAreaIds);
        }

        /// <summary>
        /// Filter (c): Get users/persons assigned to selected areas (supports multi-area via Description)
        /// </summary>
        public async Task<List<SalesTeamLookupDto>> GetSalesTeamsByAreas(List<int> areaIds)
        {
            // Filter out deleted areas from the input
            var activeAreaIds = await FilterActiveAreaIds(areaIds);
            if (activeAreaIds.Count == 0)
                return new List<SalesTeamLookupDto>();

            var allTeams = await _salesTeamRepository.GetAll().ToListAsync();

            // Collect all area IDs from all teams to resolve names in one query
            var allTeamAreaIds = allTeams
                .Where(t => !string.IsNullOrWhiteSpace(t.Description))
                .SelectMany(t => t.Description.Split(',', System.StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => { int.TryParse(s.Trim(), out var id); return id; })
                    .Where(id => id > 0))
                .Distinct()
                .ToList();

            var areaNameMap = allTeamAreaIds.Any()
                ? await _salesAreaRepository.GetAll()
                    .Where(a => allTeamAreaIds.Contains(a.Id))
                    .ToDictionaryAsync(a => a.Id, a => a.Name)
                : new System.Collections.Generic.Dictionary<int, string>();

            var result = new List<SalesTeamLookupDto>();

            foreach (var t in allTeams)
            {
                var teamAreaIds = new List<int>();

                // Parse multi-area from Description
                if (!string.IsNullOrWhiteSpace(t.Description))
                {
                    foreach (var part in t.Description.Split(','))
                    {
                        if (int.TryParse(part.Trim(), out int areaId))
                            teamAreaIds.Add(areaId);
                    }
                }

                // Fallback to single SalesAreaId
                if (teamAreaIds.Count == 0 && t.SalesAreaId.HasValue)
                    teamAreaIds.Add(t.SalesAreaId.Value);

                // Check if any of the team's active areas match the filter
                if (teamAreaIds.Any(id => activeAreaIds.Contains(id)))
                {
                    // Resolve area names
                    var areaNames = string.Join(", ", teamAreaIds
                        .Where(id => areaNameMap.ContainsKey(id))
                        .Select(id => areaNameMap[id]));

                    result.Add(new SalesTeamLookupDto
                    {
                        Id = t.Id,
                        DisplayName = t.Name,
                        IsTeam = t.IsTeam,
                        SalesAreaId = t.SalesAreaId,
                        UserId = t.ManagerId,
                        AreaNames = areaNames
                    });
                }
            }

            return result;
        }

        /// <summary>
        /// Filter (d): Get areas linked to companies in selected business sectors
        /// </summary>
        public async Task<List<SalesAreaDto>> GetAreasBySectors(List<int> sectorIds)
        {
            var areaIds = await _salesCompanyRepository.GetAll()
                .Where(c => c.SalesCompanyTypeId.HasValue && sectorIds.Contains(c.SalesCompanyTypeId.Value)
                         && c.SalesAreaId.HasValue)
                .Select(c => c.SalesAreaId.Value)
                .Distinct()
                .ToListAsync();

            // ABP auto-filters IsDeleted, so only active areas are returned
            return await _salesAreaRepository.GetAll()
                .Where(a => areaIds.Contains(a.Id))
                .Select(a => new SalesAreaDto { Id = a.Id, Name = a.Name })
                .ToListAsync();
        }

        /// <summary>
        /// Get weekly plan items for a specific week for the Mon-Sun grid
        /// </summary>
        public async Task<List<WeeklyPlanGridItemDto>> GetWeeklyPlanGrid(int planId)
        {
            var plan = await _salesWeeklyPlanRepository.FirstOrDefaultAsync(planId);
            var planName = plan?.PlanName ?? "";

            var query = _salesWeeklyPlanItemRepository.GetAll()
                .Include(i => i.SalesCompanyFk)
                .Where(i => i.SalesWeeklyPlanId == planId);

            return await query.Select(i => new WeeklyPlanGridItemDto
            {
                Id = i.Id,
                PlannedDate = i.PlannedDate,
                PlannedTime = i.PlannedTime,
                VisitType = i.VisitType,
                IsCompleted = i.IsCompleted,
                Notes = i.Notes,
                CompanyName = i.SalesCompanyFk != null ? i.SalesCompanyFk.Name : "",
                SalesCompanyId = i.SalesCompanyId,
                SalesWeeklyPlanId = i.SalesWeeklyPlanId,
                PlanName = planName,
                IsUnplanned = i.IsUnplanned
            }).OrderBy(i => i.PlannedDate).ThenBy(i => i.PlannedTime).ToListAsync();
        }

        /// <summary>
        /// Get company cards for sidebar based on filter type.
        /// Person/Team: uses Description (comma-separated area IDs) to find companies in those areas.
        /// Area: direct area filter.
        /// Sector: direct sector filter.
        /// </summary>
        public async Task<List<CompanyCardDto>> GetCompaniesByFilter(GetCompaniesByFilterInput input)
        {
            var filterType = input.FilterType;
            var salesTeamId = input.SalesTeamId;
            var areaIds = input.AreaIds ?? new List<int>();
            var sectorIds = input.SectorIds ?? new List<int>();

            var companyAreaIds = new List<int>();

            if (filterType == "person" || filterType == "team")
            {
                if (!salesTeamId.HasValue)
                    return new List<CompanyCardDto>();

                var team = await _salesTeamRepository.FirstOrDefaultAsync(salesTeamId.Value);
                if (team == null)
                    return new List<CompanyCardDto>();

                // Parse multi-area from Description
                if (!string.IsNullOrWhiteSpace(team.Description))
                {
                    foreach (var part in team.Description.Split(','))
                    {
                        if (int.TryParse(part.Trim(), out int areaId))
                            companyAreaIds.Add(areaId);
                    }
                }

                // Fallback to single SalesAreaId
                if (companyAreaIds.Count == 0 && team.SalesAreaId.HasValue)
                    companyAreaIds.Add(team.SalesAreaId.Value);

                // Filter out deleted areas
                companyAreaIds = await FilterActiveAreaIds(companyAreaIds);

                // If frontend sent specific areaIds (user deselected some), narrow down
                if (areaIds != null && areaIds.Count > 0)
                {
                    var activeFilterAreaIds = await FilterActiveAreaIds(areaIds);
                    companyAreaIds = companyAreaIds.Intersect(activeFilterAreaIds).ToList();
                }
            }
            else if (filterType == "area")
            {
                // Filter out deleted areas from the input
                companyAreaIds = await FilterActiveAreaIds(areaIds);

                // If a team/user is also selected, narrow areas to that team's areas
                if (salesTeamId.HasValue)
                {
                    var teamAreaIds = await GetTeamAreaIds(salesTeamId.Value);
                    companyAreaIds = companyAreaIds.Intersect(teamAreaIds).ToList();
                }
            }
            else if (filterType == "sector")
            {
                // For sector, get companies by SalesCompanyTypeId and optionally by area
                if (sectorIds == null || sectorIds.Count == 0)
                    return new List<CompanyCardDto>();

                // Get active (non-deleted) area IDs to exclude companies in deleted areas
                var activeAreaIdSet = await _salesAreaRepository.GetAll().Select(a => a.Id).ToListAsync();

                var query = _salesCompanyRepository.GetAll()
                    .Include(c => c.SalesAreaFk)
                    .Include(c => c.SalesCompanyTypeFk)
                    .Where(c => c.IsActive && c.SalesCompanyTypeId.HasValue && sectorIds.Contains(c.SalesCompanyTypeId.Value))
                    .Where(c => !c.SalesAreaId.HasValue || activeAreaIdSet.Contains(c.SalesAreaId.Value));

                // If a team/user is also selected, narrow to that team's areas
                if (salesTeamId.HasValue)
                {
                    var teamAreaIds = await GetTeamAreaIds(salesTeamId.Value);
                    query = query.Where(c => c.SalesAreaId.HasValue && teamAreaIds.Contains(c.SalesAreaId.Value));
                }

                return await query.Select(c => new CompanyCardDto
                    {
                        Id = c.Id,
                        Name = c.Name,
                        SectorName = c.SalesCompanyTypeFk != null ? c.SalesCompanyTypeFk.Name : "",
                        AreaName = c.SalesAreaFk != null ? c.SalesAreaFk.Name : "",
                        Phone = c.Phone,
                        ContactPerson = c.ContactPerson,
                        Designation = c.Designation,
                        SalesAreaId = c.SalesAreaId,
                        SalesCompanyTypeId = c.SalesCompanyTypeId,
                        Latitude = c.Latitude,
                        Longitude = c.Longitude,
                        LastVisitDate = c.LastVisitDate
                    }).OrderBy(c => c.Name).ToListAsync();
            }

            if (companyAreaIds.Count == 0)
                return new List<CompanyCardDto>();

            var areaQuery = _salesCompanyRepository.GetAll()
                .Include(c => c.SalesAreaFk)
                .Include(c => c.SalesCompanyTypeFk)
                .Where(c => c.IsActive && c.SalesAreaId.HasValue && companyAreaIds.Contains(c.SalesAreaId.Value));

            // Also filter by sectors if provided
            if (sectorIds != null && sectorIds.Count > 0)
            {
                areaQuery = areaQuery.Where(c => c.SalesCompanyTypeId.HasValue && sectorIds.Contains(c.SalesCompanyTypeId.Value));
            }

            return await areaQuery.Select(c => new CompanyCardDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    SectorName = c.SalesCompanyTypeFk != null ? c.SalesCompanyTypeFk.Name : "",
                    AreaName = c.SalesAreaFk != null ? c.SalesAreaFk.Name : "",
                    Phone = c.Phone,
                    ContactPerson = c.ContactPerson,
                    Designation = c.Designation,
                    SalesAreaId = c.SalesAreaId,
                    SalesCompanyTypeId = c.SalesCompanyTypeId,
                    Latitude = c.Latitude,
                    Longitude = c.Longitude,
                    LastVisitDate = c.LastVisitDate
                }).OrderBy(c => c.Name).ToListAsync();
        }

        public async Task<List<CompanyCardDto>> GetCompaniesByIds(List<int> companyIds)
        {
            if (companyIds == null || companyIds.Count == 0)
                return new List<CompanyCardDto>();

            return await _salesCompanyRepository.GetAll()
                .Include(c => c.SalesAreaFk)
                .Include(c => c.SalesCompanyTypeFk)
                .Where(c => companyIds.Contains(c.Id))
                .Select(c => new CompanyCardDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Address = c.Address,
                    SectorName = c.SalesCompanyTypeFk != null ? c.SalesCompanyTypeFk.Name : "",
                    AreaName = c.SalesAreaFk != null ? c.SalesAreaFk.Name : "",
                    Phone = c.Phone,
                    ContactPerson = c.ContactPerson,
                    Designation = c.Designation,
                    SalesAreaId = c.SalesAreaId,
                    SalesCompanyTypeId = c.SalesCompanyTypeId,
                    Latitude = c.Latitude,
                    Longitude = c.Longitude,
                    LastVisitDate = c.LastVisitDate
                }).ToListAsync();
        }

        public async Task NotifyManagerRouteOptimized(RouteOptimizedNotificationInput input)
        {
            if (!input.SalesTeamId.HasValue)
                return;

            var team = await _salesTeamRepository.GetAll()
                .Include(t => t.ManagerFk)
                .FirstOrDefaultAsync(t => t.Id == input.SalesTeamId.Value);

            if (team == null || !team.ManagerId.HasValue || team.ManagerFk == null)
                return;

            var manager = team.ManagerFk;
            if (string.IsNullOrWhiteSpace(manager.EmailAddress))
                return;

            var currentUser = await GetCurrentUserAsync();
            var senderName = currentUser.FullName ?? currentUser.UserName;

            var routeLines = (input.RouteText ?? "").Replace("\n", "<br/>");

            var body = $@"
<div style='font-family:Segoe UI,Arial,sans-serif;max-width:600px;margin:0 auto;'>
    <div style='background:#341F97;color:white;padding:16px 24px;border-radius:8px 8px 0 0;'>
        <h3 style='margin:0;'>{L("RouteOptimizedNotification")}</h3>
    </div>
    <div style='padding:20px 24px;border:1px solid #e0e0e0;border-top:none;border-radius:0 0 8px 8px;'>
        <p style='margin:0 0 12px;color:#333;'>{string.Format(L("RouteOptimizedByUser"), $"<b>{senderName}</b>")}</p>
        <div style='background:#f8f9fa;padding:16px;border-radius:8px;margin-bottom:16px;border-left:4px solid #341F97;'>
            <p style='margin:0 0 8px;font-weight:600;color:#341F97;'>{input.DayLabel}</p>
            <p style='margin:0 0 4px;'><b>{input.TotalStops}</b> {L("Stops")} &bull; <b>{input.TotalDistanceKm:F1}</b> km &bull; <b>{input.TotalDurationMin}</b> min</p>
        </div>
        <div style='background:#fafafa;padding:12px 16px;border-radius:8px;margin-bottom:16px;font-size:13px;line-height:1.8;'>
            {routeLines}
        </div>
        {(string.IsNullOrWhiteSpace(input.GoogleMapsUrl) ? "" : $@"<a href='{input.GoogleMapsUrl}' target='_blank' style='display:inline-block;background:#341F97;color:white;padding:10px 20px;border-radius:6px;text-decoration:none;font-weight:600;'>{L("ViewRouteInGoogleMaps")}</a>")}
    </div>
</div>";

            try
            {
                await _emailSender.SendAsync(
                    manager.EmailAddress,
                    L("RouteOptimizedNotification"),
                    body,
                    isBodyHtml: true
                );
            }
            catch
            {
                // Email failure should not break the route optimization flow
            }
        }

        /// <summary>
        /// Save weekly plan items (batch save from drag-drop grid).
        /// If PlanId is set, updates existing plan and replaces items in the current 7-day window.
        /// If PlanId is null, creates a new plan.
        /// </summary>
        [AbpAuthorize(AppPermissions.Pages_SalesWeeklyPlans_Create)]
        public async Task SaveWeeklyPlanItems(SaveWeeklyPlanItemsInput input)
        {
            SalesWeeklyPlan plan;
            var windowStart = input.StartDate.Date;
            var windowEnd = windowStart.AddDays(7);

            if (input.PlanId.HasValue)
            {
                // Update existing plan
                plan = await _salesWeeklyPlanRepository.FirstOrDefaultAsync(input.PlanId.Value);
                if (plan == null)
                    throw new UserFriendlyException("Plan not found");

                plan.PlanName = input.PlanName ?? plan.PlanName;
                plan.EndDate = input.EndDate ?? plan.EndDate;
                plan.FilterContext = input.FilterContext ?? plan.FilterContext;
                plan.Notes = input.Notes ?? plan.Notes;
                plan.SalesTeamId = input.SalesTeamId ?? plan.SalesTeamId;

                // Delete ALL existing items for this plan (full re-save)
                var existingItems = await _salesWeeklyPlanItemRepository.GetAll()
                    .Where(i => i.SalesWeeklyPlanId == plan.Id)
                    .ToListAsync();

                foreach (var existing in existingItems)
                {
                    await _salesWeeklyPlanItemRepository.DeleteAsync(existing.Id);
                }
            }
            else
            {
                // Create new plan
                plan = new SalesWeeklyPlan
                {
                    StartDate = input.StartDate,
                    EndDate = input.EndDate,
                    PlanName = input.PlanName,
                    FilterContext = input.FilterContext,
                    UserId = AbpSession.UserId,
                    Status = 1,
                    Notes = input.Notes,
                    SalesTeamId = input.SalesTeamId,
                    TenantId = AbpSession.TenantId
                };
                await _salesWeeklyPlanRepository.InsertAndGetIdAsync(plan);
                await CurrentUnitOfWork.SaveChangesAsync();
            }

            // Insert items from drag-drop
            if (input.Items != null)
            {
                foreach (var item in input.Items)
                {
                    DateTime? plannedTime = null;
                    if (!string.IsNullOrWhiteSpace(item.PlannedTime))
                    {
                        if (TimeSpan.TryParse(item.PlannedTime, out TimeSpan ts))
                        {
                            plannedTime = item.PlannedDate.Date.Add(ts);
                        }
                    }

                    var planItem = new SalesWeeklyPlanItem
                    {
                        SalesWeeklyPlanId = plan.Id,
                        SalesCompanyId = item.SalesCompanyId,
                        PlannedDate = item.PlannedDate,
                        PlannedTime = plannedTime,
                        Notes = item.Notes,
                        IsCompleted = false,
                        IsUnplanned = item.IsUnplanned,
                        TenantId = AbpSession.TenantId
                    };
                    await _salesWeeklyPlanItemRepository.InsertAsync(planItem);
                }
            }
        }

        /// <summary>
        /// Get saved plans list. Used by the plan selector dropdown.
        /// </summary>
        public async Task<List<SavedPlanLookupDto>> GetSavedPlans()
        {
            return await _salesWeeklyPlanRepository.GetAll()
                .OrderByDescending(p => p.CreationTime)
                .Select(p => new SavedPlanLookupDto
                {
                    Id = p.Id,
                    PlanName = p.PlanName,
                    StartDate = p.StartDate,
                    EndDate = p.EndDate,
                    FilterContext = p.FilterContext,
                    ItemCount = _salesWeeklyPlanItemRepository.GetAll().Count(i => i.SalesWeeklyPlanId == p.Id),
                    CreationTime = p.CreationTime
                }).ToListAsync();
        }

        public async Task<SavedPlanWithItemsDto> GetPlanByStartDate(DateTime startDate)
        {
            var planStartDate = startDate.Date;

            // Find the most recent plan whose StartDate falls on the same day
            var plan = await _salesWeeklyPlanRepository.GetAll()
                .Where(p => p.StartDate.HasValue && p.StartDate.Value.Date == planStartDate)
                .OrderByDescending(p => p.CreationTime)
                .FirstOrDefaultAsync();

            if (plan == null)
                return null;

            return await BuildPlanWithItemsDto(plan);
        }

        public async Task<SavedPlanWithItemsDto> GetPlanById(int planId)
        {
            var plan = await _salesWeeklyPlanRepository.FirstOrDefaultAsync(planId);
            if (plan == null)
                return null;

            return await BuildPlanWithItemsDto(plan);
        }

        private async Task<SavedPlanWithItemsDto> BuildPlanWithItemsDto(SalesWeeklyPlan plan)
        {
            var items = await _salesWeeklyPlanItemRepository.GetAll()
                .Include(i => i.SalesCompanyFk)
                .Where(i => i.SalesWeeklyPlanId == plan.Id)
                .Select(i => new WeeklyPlanGridItemDto
                {
                    Id = i.Id,
                    PlannedDate = i.PlannedDate,
                    PlannedTime = i.PlannedTime,
                    VisitType = i.VisitType,
                    IsCompleted = i.IsCompleted,
                    Notes = i.Notes,
                    CompanyName = i.SalesCompanyFk != null ? i.SalesCompanyFk.Name : "",
                    SalesCompanyId = i.SalesCompanyId,
                    SalesWeeklyPlanId = i.SalesWeeklyPlanId,
                    PlanName = plan.PlanName,
                    IsUnplanned = i.IsUnplanned,
                    SalesVisitId = i.SalesVisitId
                }).OrderBy(i => i.PlannedDate).ThenBy(i => i.PlannedTime).ToListAsync();

            return new SavedPlanWithItemsDto
            {
                Id = plan.Id,
                PlanName = plan.PlanName,
                StartDate = plan.StartDate,
                EndDate = plan.EndDate,
                FilterContext = plan.FilterContext,
                SalesTeamId = plan.SalesTeamId,
                UserId = plan.UserId,
                Items = items
            };
        }

        public async Task MarkItemCompleted(MarkItemCompletedInput input)
        {
            var item = await _salesWeeklyPlanItemRepository.GetAsync(input.Id);
            item.IsCompleted = true;
            if (input.SalesVisitId.HasValue)
            {
                item.SalesVisitId = input.SalesVisitId.Value;
            }
            if (input.SalesCompanyId.HasValue && input.SalesCompanyId.Value > 0)
            {
                item.SalesCompanyId = input.SalesCompanyId.Value;
            }

            // Auto-find visit ID if not already linked
            if (!item.SalesVisitId.HasValue && item.SalesCompanyId.HasValue && item.PlannedDate.HasValue)
            {
                var visitDate = item.PlannedDate.Value.Date;
                var visit = await _salesVisitRepository.GetAll()
                    .Where(v => v.SalesCompanyId == item.SalesCompanyId
                             && v.VisitDate.HasValue && v.VisitDate.Value.Date == visitDate)
                    .OrderByDescending(v => v.CreationTime)
                    .FirstOrDefaultAsync();
                if (visit != null)
                {
                    item.SalesVisitId = visit.Id;
                }
            }

            await _salesWeeklyPlanItemRepository.UpdateAsync(item);
        }

        public async Task<List<WeeklyPlanGridItemDto>> AddUnplannedVisitToPlan(AddUnplannedVisitInput input)
        {
            var plan = await _salesWeeklyPlanRepository.FirstOrDefaultAsync(input.PlanId);
            if (plan == null)
                throw new UserFriendlyException("Plan not found. Please save the plan first.");

            var count = input.Count > 0 ? input.Count : 1;
            var result = new List<WeeklyPlanGridItemDto>();

            string companyName = "";
            if (input.SalesCompanyId.HasValue)
            {
                var company = await _salesCompanyRepository.FirstOrDefaultAsync(input.SalesCompanyId.Value);
                companyName = company?.Name ?? "";
            }

            for (int i = 0; i < count; i++)
            {
                var newItem = new SalesWeeklyPlanItem
                {
                    SalesWeeklyPlanId = plan.Id,
                    SalesCompanyId = input.SalesCompanyId,
                    PlannedDate = input.PlannedDate.Date,
                    IsCompleted = input.IsCompleted,
                    IsUnplanned = true,
                    Notes = input.Notes,
                    TenantId = AbpSession.TenantId
                };
                var itemId = await _salesWeeklyPlanItemRepository.InsertAndGetIdAsync(newItem);
                await CurrentUnitOfWork.SaveChangesAsync();

                result.Add(new WeeklyPlanGridItemDto
                {
                    Id = itemId,
                    PlannedDate = newItem.PlannedDate,
                    IsCompleted = input.IsCompleted,
                    IsUnplanned = true,
                    Notes = input.Notes,
                    CompanyName = companyName,
                    SalesCompanyId = input.SalesCompanyId,
                    SalesWeeklyPlanId = plan.Id,
                    PlanName = plan.PlanName
                });
            }

            return result;
        }

        public async Task<List<FollowUpSuggestionDto>> GetFollowUpSuggestionsForWeek(DateTime weekStartDate)
        {
            var weekStart = weekStartDate.Date;
            var weekEnd = weekStart.AddDays(7);
            var cutoffDate = DateTime.Now.AddDays(-90);

            var visits = await _salesVisitRepository.GetAll()
                .Include(v => v.SalesCompanyFk)
                .Where(v => v.ActionsJson != null && v.ActionsJson != ""
                    && v.VisitDate >= cutoffDate)
                .ToListAsync();

            var result = new List<FollowUpSuggestionDto>();

            foreach (var visit in visits)
            {
                List<FollowUpActionItem> actions;
                try { actions = JsonConvert.DeserializeObject<List<FollowUpActionItem>>(visit.ActionsJson); }
                catch { continue; }
                if (actions == null) continue;

                foreach (var a in actions)
                {
                    if (a.type != 2 || a.done) continue; // Only follow-ups, not completed
                    if (string.IsNullOrEmpty(a.due)) continue;
                    if (!DateTime.TryParse(a.due, out var dueDate)) continue;

                    if (dueDate.Date >= weekStart && dueDate.Date < weekEnd)
                    {
                        result.Add(new FollowUpSuggestionDto
                        {
                            SalesCompanyId = visit.SalesCompanyId ?? 0,
                            CompanyName = visit.SalesCompanyFk?.Name ?? "",
                            FollowUpDate = a.due,
                            ActionCategory = a.cat,
                            Description = a.desc
                        });
                    }
                }
            }

            return result.OrderBy(r => r.FollowUpDate).ToList();
        }

        // Internal helper class matching JSON structure
        private class FollowUpActionItem
        {
            public int type { get; set; }
            public int cat { get; set; }
            public string desc { get; set; }
            public string due { get; set; }
            public bool done { get; set; }
            public string doneDate { get; set; }
        }
    }
}