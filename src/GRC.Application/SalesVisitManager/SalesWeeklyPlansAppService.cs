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
        public SalesWeeklyPlansAppService(IRepository<SalesWeeklyPlan> salesWeeklyPlanRepository, IRepository<User, long> lookup_userRepository, IRepository<SalesArea> salesAreaRepository, IRepository<SalesCompanyType> salesCompanyTypeRepository)
        {
            _salesWeeklyPlanRepository = salesWeeklyPlanRepository;
            _lookup_userRepository = lookup_userRepository;
            _salesAreaRepository = salesAreaRepository;
           _salesCompanyTypeRepository = salesCompanyTypeRepository;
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
    }
}