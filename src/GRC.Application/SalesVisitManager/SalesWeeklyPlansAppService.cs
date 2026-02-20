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

        public SalesWeeklyPlansAppService(
            IRepository<SalesWeeklyPlan> salesWeeklyPlanRepository,
            IRepository<User, long> lookup_userRepository,
            IRepository<SalesArea> salesAreaRepository,
            IRepository<SalesCompanyType> salesCompanyTypeRepository,
            IRepository<SalesTeam> salesTeamRepository,
            IRepository<SalesTeamMember> salesTeamMemberRepository,
            IRepository<SalesCompany> salesCompanyRepository,
            IRepository<SalesWeeklyPlanItem> salesWeeklyPlanItemRepository)
        {
            _salesWeeklyPlanRepository = salesWeeklyPlanRepository;
            _lookup_userRepository = lookup_userRepository;
            _salesAreaRepository = salesAreaRepository;
            _salesCompanyTypeRepository = salesCompanyTypeRepository;
            _salesTeamRepository = salesTeamRepository;
            _salesTeamMemberRepository = salesTeamMemberRepository;
            _salesCompanyRepository = salesCompanyRepository;
            _salesWeeklyPlanItemRepository = salesWeeklyPlanItemRepository;
        }

        public async Task<PagedResultDto<GetSalesWeeklyPlanForViewDto>> GetAll(GetAllSalesWeeklyPlansInput input)
        {

            var filteredSalesWeeklyPlans = _salesWeeklyPlanRepository.GetAll()
                        .Include(e => e.UserFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Notes.Contains(input.Filter))
                        .WhereIf(input.MinWeekStartDateFilter != null, e => e.WeekStartDate >= input.MinWeekStartDateFilter)
                        .WhereIf(input.MaxWeekStartDateFilter != null, e => e.WeekStartDate <= input.MaxWeekStartDateFilter)
                        .WhereIf(input.MinWeekEndDateFilter != null, e => e.WeekEndDate >= input.MinWeekEndDateFilter)
                        .WhereIf(input.MaxWeekEndDateFilter != null, e => e.WeekEndDate <= input.MaxWeekEndDateFilter)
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

                                   select new
                                   {

                                       o.WeekStartDate,
                                       o.WeekEndDate,
                                       o.DailyVisitTarget,
                                       o.NewVisitRatio,
                                       o.OptimizeRoute,
                                       o.Status,
                                       o.Notes,
                                       Id = o.Id,
                                       UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString()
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

                        WeekStartDate = o.WeekStartDate,
                        WeekEndDate = o.WeekEndDate,
                        DailyVisitTarget = o.DailyVisitTarget,
                        NewVisitRatio = o.NewVisitRatio,
                        OptimizeRoute = o.OptimizeRoute,
                        Status = o.Status,
                        Notes = o.Notes,
                        Id = o.Id,
                    },
                    UserName = o.UserName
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
                    SalesAreaId = t.SalesAreaId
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
                    SalesAreaId = t.SalesAreaId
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
                    SalesAreaId = t.SalesAreaId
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

            return await _salesAreaRepository.GetAll()
                .Where(a => areaIds.Contains(a.Id))
                .Select(a => new SalesAreaDto { Id = a.Id, Name = a.Name })
                .ToListAsync();
        }

        /// <summary>
        /// Filter (c): Get users/persons assigned to selected areas (supports multi-area via Description)
        /// </summary>
        public async Task<List<SalesTeamLookupDto>> GetSalesTeamsByAreas(List<int> areaIds)
        {
            var allTeams = await _salesTeamRepository.GetAll().ToListAsync();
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

                // Check if any of the team's areas match the filter
                if (teamAreaIds.Any(id => areaIds.Contains(id)))
                {
                    result.Add(new SalesTeamLookupDto
                    {
                        Id = t.Id,
                        DisplayName = t.Name,
                        IsTeam = t.IsTeam,
                        SalesAreaId = t.SalesAreaId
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
                SalesWeeklyPlanId = i.SalesWeeklyPlanId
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
            }
            else if (filterType == "area")
            {
                companyAreaIds = areaIds ?? new List<int>();
            }
            else if (filterType == "sector")
            {
                // For sector, get companies directly by SalesCompanyTypeId
                if (sectorIds == null || sectorIds.Count == 0)
                    return new List<CompanyCardDto>();

                return await _salesCompanyRepository.GetAll()
                    .Include(c => c.SalesAreaFk)
                    .Include(c => c.SalesCompanyTypeFk)
                    .Where(c => c.IsActive && c.SalesCompanyTypeId.HasValue && sectorIds.Contains(c.SalesCompanyTypeId.Value))
                    .Select(c => new CompanyCardDto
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

            return await _salesCompanyRepository.GetAll()
                .Include(c => c.SalesAreaFk)
                .Include(c => c.SalesCompanyTypeFk)
                .Where(c => c.IsActive && c.SalesAreaId.HasValue && companyAreaIds.Contains(c.SalesAreaId.Value))
                .Select(c => new CompanyCardDto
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
                    LastVisitDate = c.LastVisitDate
                }).OrderBy(c => c.Name).ToListAsync();
        }

        /// <summary>
        /// Save all weekly plan items (batch save from drag-drop grid).
        /// Creates or finds the weekly plan, then replaces all items for that week/team.
        /// </summary>
        [AbpAuthorize(AppPermissions.Pages_SalesWeeklyPlans_Create)]
        public async Task SaveWeeklyPlanItems(SaveWeeklyPlanItemsInput input)
        {
            var weekEndDate = input.WeekStartDate.AddDays(6);

            // Always create a new plan (keep old plans in the list)
            var plan = new SalesWeeklyPlan
            {
                WeekStartDate = input.WeekStartDate,
                WeekEndDate = weekEndDate,
                PlanName = input.PlanName,
                FilterContext = input.FilterContext,
                UserId = AbpSession.UserId,
                Status = 1, // Active
                Notes = input.Notes,
                TenantId = AbpSession.TenantId
            };
            await _salesWeeklyPlanRepository.InsertAndGetIdAsync(plan);
            await CurrentUnitOfWork.SaveChangesAsync();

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
                    WeekStartDate = p.WeekStartDate,
                    WeekEndDate = p.WeekEndDate,
                    FilterContext = p.FilterContext,
                    ItemCount = _salesWeeklyPlanItemRepository.GetAll().Count(i => i.SalesWeeklyPlanId == p.Id),
                    CreationTime = p.CreationTime
                }).ToListAsync();
        }

        public async Task<SavedPlanWithItemsDto> GetPlanByWeekStart(DateTime weekStartDate)
        {
            var startDate = weekStartDate.Date;
            var endDate = startDate.AddDays(6);

            // Find the most recent plan whose WeekStartDate falls on the same day
            var plan = await _salesWeeklyPlanRepository.GetAll()
                .Where(p => p.WeekStartDate.HasValue && p.WeekStartDate.Value.Date == startDate)
                .OrderByDescending(p => p.CreationTime)
                .FirstOrDefaultAsync();

            if (plan == null)
                return null;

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
                    SalesWeeklyPlanId = i.SalesWeeklyPlanId
                }).OrderBy(i => i.PlannedDate).ThenBy(i => i.PlannedTime).ToListAsync();

            return new SavedPlanWithItemsDto
            {
                Id = plan.Id,
                PlanName = plan.PlanName,
                WeekStartDate = plan.WeekStartDate,
                WeekEndDate = plan.WeekEndDate,
                FilterContext = plan.FilterContext,
                Items = items
            };
        }

        public async Task MarkItemCompleted(EntityDto input)
        {
            var item = await _salesWeeklyPlanItemRepository.GetAsync(input.Id);
            item.IsCompleted = true;
            await _salesWeeklyPlanItemRepository.UpdateAsync(item);
        }
    }
}