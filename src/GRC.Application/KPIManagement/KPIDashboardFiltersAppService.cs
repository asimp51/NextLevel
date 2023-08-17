using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.KPIManagement.Exporting;
using GRC.KPIManagement.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.UI;
using GRC.Storage;
using System.Globalization;

namespace GRC.KPIManagement
{
    public class KPIDashboardFiltersAppService : GRCAppServiceBase, IKPIDashboardFiltersAppService
    {
        private readonly IRepository<KPIDashboardFilter> _kpiDashboardFilterRepository;
        private readonly IKPIDashboardFiltersExcelExporter _kpiDashboardFiltersExcelExporter;

        public KPIDashboardFiltersAppService(IRepository<KPIDashboardFilter> kpiDashboardFilterRepository, IKPIDashboardFiltersExcelExporter kpiDashboardFiltersExcelExporter)
        {
            _kpiDashboardFilterRepository = kpiDashboardFilterRepository;
            _kpiDashboardFiltersExcelExporter = kpiDashboardFiltersExcelExporter;

        }

        public async Task<PagedResultDto<GetKPIDashboardFilterForViewDto>> GetAll(GetAllKPIDashboardFiltersInput input)
        {

            var filteredKPIDashboardFilters = _kpiDashboardFilterRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.UserList.Contains(input.Filter))
                        .WhereIf(input.MinFirstStartDateFilter != null, e => e.FirstStartDate >= input.MinFirstStartDateFilter)
                        .WhereIf(input.MaxFirstStartDateFilter != null, e => e.FirstStartDate <= input.MaxFirstStartDateFilter)
                        .WhereIf(input.MinSecondStartDateFilter != null, e => e.SecondStartDate >= input.MinSecondStartDateFilter)
                        .WhereIf(input.MaxSecondStartDateFilter != null, e => e.SecondStartDate <= input.MaxSecondStartDateFilter)
                        .WhereIf(input.MinFirstEndDateFilter != null, e => e.FirstEndDate >= input.MinFirstEndDateFilter)
                        .WhereIf(input.MaxFirstEndDateFilter != null, e => e.FirstEndDate <= input.MaxFirstEndDateFilter)
                        .WhereIf(input.MinSecondEndDateFilter != null, e => e.SecondEndDate >= input.MinSecondEndDateFilter)
                        .WhereIf(input.MaxSecondEndDateFilter != null, e => e.SecondEndDate <= input.MaxSecondEndDateFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.UserListFilter), e => e.UserList == input.UserListFilter)
                        .WhereIf(input.MinChartTypeFilter != null, e => e.ChartType >= input.MinChartTypeFilter)
                        .WhereIf(input.MaxChartTypeFilter != null, e => e.ChartType <= input.MaxChartTypeFilter)
                        .WhereIf(input.MinFrequencyFilter != null, e => e.Frequency >= input.MinFrequencyFilter)
                        .WhereIf(input.MaxFrequencyFilter != null, e => e.Frequency <= input.MaxFrequencyFilter)
                        .WhereIf(input.MinFirstKPIIdFilter != null, e => e.FirstKPIId >= input.MinFirstKPIIdFilter)
                        .WhereIf(input.MaxFirstKPIIdFilter != null, e => e.FirstKPIId <= input.MaxFirstKPIIdFilter)
                        .WhereIf(input.MinSecondKPIIdFilter != null, e => e.SecondKPIId >= input.MinSecondKPIIdFilter)
                        .WhereIf(input.MaxSecondKPIIdFilter != null, e => e.SecondKPIId <= input.MaxSecondKPIIdFilter)
                        .WhereIf(input.ShowTargetFilter.HasValue && input.ShowTargetFilter > -1, e => (input.ShowTargetFilter == 1 && e.ShowTarget) || (input.ShowTargetFilter == 0 && !e.ShowTarget))
                        .WhereIf(input.ShowAverageFilter.HasValue && input.ShowAverageFilter > -1, e => (input.ShowAverageFilter == 1 && e.ShowAverage) || (input.ShowAverageFilter == 0 && !e.ShowAverage))
                        .WhereIf(input.ShowValueFilter.HasValue && input.ShowValueFilter > -1, e => (input.ShowValueFilter == 1 && e.ShowValue) || (input.ShowValueFilter == 0 && !e.ShowValue))
                        .WhereIf(input.InvertFilter.HasValue && input.InvertFilter > -1, e => (input.InvertFilter == 1 && e.Invert) || (input.InvertFilter == 0 && !e.Invert));

            var pagedAndFilteredKPIDashboardFilters = filteredKPIDashboardFilters
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var kpiDashboardFilters = from o in pagedAndFilteredKPIDashboardFilters
                                      select new
                                      {

                                          o.FirstStartDate,
                                          o.SecondStartDate,
                                          o.FirstEndDate,
                                          o.SecondEndDate,
                                          o.UserList,
                                          o.ChartType,
                                          o.Frequency,
                                          o.FirstKPIId,
                                          o.SecondKPIId,
                                          o.ShowTarget,
                                          o.ShowAverage,
                                          o.ShowValue,
                                          o.ShowCumulative,
                                          o.Invert,
                                          Id = o.Id
                                      };

            var totalCount = await filteredKPIDashboardFilters.CountAsync();

            var dbList = await kpiDashboardFilters.ToListAsync();
            var results = new List<GetKPIDashboardFilterForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetKPIDashboardFilterForViewDto()
                {
                    KPIDashboardFilter = new KPIDashboardFilterDto
                    {

                        FirstStartDate = o.FirstStartDate,
                        SecondStartDate = o.SecondStartDate,
                        FirstEndDate = o.FirstEndDate,
                        SecondEndDate = o.SecondEndDate,
                        UserList = o.UserList,
                        ChartType = o.ChartType,
                        Frequency = o.Frequency,
                        FirstKPIId = o.FirstKPIId,
                        SecondKPIId = o.SecondKPIId,
                        ShowTarget = o.ShowTarget,
                        ShowAverage = o.ShowAverage,
                        ShowValue = o.ShowValue,
                        ShowCumulative = o.ShowCumulative,
                        Invert = o.Invert,
                        Id = o.Id,
                    }
                };

                results.Add(res);
            }

            return new PagedResultDto<GetKPIDashboardFilterForViewDto>(
                totalCount,
                results
            );

        }

        public async Task<GetKPIDashboardFilterForViewDto> GetKPIDashboardFilterForView(int id)
        {
            var kpiDashboardFilter = await _kpiDashboardFilterRepository.GetAsync(id);

            var output = new GetKPIDashboardFilterForViewDto { KPIDashboardFilter = ObjectMapper.Map<KPIDashboardFilterDto>(kpiDashboardFilter) };

            return output;
        }

        public async Task<GetKPIDashboardFilterForEditOutput> GetKPIDashboardFilterForEdit(string WidgetGuid)
        {
            var kpiDashboardFilter = await _kpiDashboardFilterRepository.FirstOrDefaultAsync(c=>c.DashboardGuid== WidgetGuid);

            var output = new GetKPIDashboardFilterForEditOutput { KPIDashboardFilter = ObjectMapper.Map<CreateOrEditKPIDashboardFilterDto>(kpiDashboardFilter) };

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditKPIDashboardFilterDto input)
        {
            input.FirstStartDate = DateTime.ParseExact(input.FirstStartDateS, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            input.FirstEndDate = DateTime.ParseExact(input.FirstEndDateS, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            if (input.SecondStartDateS!=null && input.SecondEndDateS!=null)
            {
                input.SecondStartDate = DateTime.ParseExact(input.SecondStartDateS, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                input.SecondEndDate = DateTime.ParseExact(input.SecondEndDateS, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            }

                if (input.Id == null)
            {
                await Create(input);
            }
            else
            {
                await Update(input);
            }
        }

        protected virtual async Task Create(CreateOrEditKPIDashboardFilterDto input)
        {
            var kpiDashboardFilter = ObjectMapper.Map<KPIDashboardFilter>(input);

            if (AbpSession.TenantId != null)
            {
                kpiDashboardFilter.TenantId = (int?)AbpSession.TenantId;
            }

            await _kpiDashboardFilterRepository.InsertAsync(kpiDashboardFilter);

        }

        [AbpAuthorize(AppPermissions.Pages_KPIDashboardFilters_Edit)]
        protected virtual async Task Update(CreateOrEditKPIDashboardFilterDto input)
        {
            var kpiDashboardFilter = await _kpiDashboardFilterRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, kpiDashboardFilter);

        }

        [AbpAuthorize(AppPermissions.Pages_KPIDashboardFilters_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _kpiDashboardFilterRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetKPIDashboardFiltersToExcel(GetAllKPIDashboardFiltersForExcelInput input)
        {

            var filteredKPIDashboardFilters = _kpiDashboardFilterRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.UserList.Contains(input.Filter))
                        .WhereIf(input.MinFirstStartDateFilter != null, e => e.FirstStartDate >= input.MinFirstStartDateFilter)
                        .WhereIf(input.MaxFirstStartDateFilter != null, e => e.FirstStartDate <= input.MaxFirstStartDateFilter)
                        .WhereIf(input.MinSecondStartDateFilter != null, e => e.SecondStartDate >= input.MinSecondStartDateFilter)
                        .WhereIf(input.MaxSecondStartDateFilter != null, e => e.SecondStartDate <= input.MaxSecondStartDateFilter)
                        .WhereIf(input.MinFirstEndDateFilter != null, e => e.FirstEndDate >= input.MinFirstEndDateFilter)
                        .WhereIf(input.MaxFirstEndDateFilter != null, e => e.FirstEndDate <= input.MaxFirstEndDateFilter)
                        .WhereIf(input.MinSecondEndDateFilter != null, e => e.SecondEndDate >= input.MinSecondEndDateFilter)
                        .WhereIf(input.MaxSecondEndDateFilter != null, e => e.SecondEndDate <= input.MaxSecondEndDateFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.UserListFilter), e => e.UserList == input.UserListFilter)
                        .WhereIf(input.MinChartTypeFilter != null, e => e.ChartType >= input.MinChartTypeFilter)
                        .WhereIf(input.MaxChartTypeFilter != null, e => e.ChartType <= input.MaxChartTypeFilter)
                        .WhereIf(input.MinFrequencyFilter != null, e => e.Frequency >= input.MinFrequencyFilter)
                        .WhereIf(input.MaxFrequencyFilter != null, e => e.Frequency <= input.MaxFrequencyFilter)
                        .WhereIf(input.MinFirstKPIIdFilter != null, e => e.FirstKPIId >= input.MinFirstKPIIdFilter)
                        .WhereIf(input.MaxFirstKPIIdFilter != null, e => e.FirstKPIId <= input.MaxFirstKPIIdFilter)
                        .WhereIf(input.MinSecondKPIIdFilter != null, e => e.SecondKPIId >= input.MinSecondKPIIdFilter)
                        .WhereIf(input.MaxSecondKPIIdFilter != null, e => e.SecondKPIId <= input.MaxSecondKPIIdFilter)
                        .WhereIf(input.ShowTargetFilter.HasValue && input.ShowTargetFilter > -1, e => (input.ShowTargetFilter == 1 && e.ShowTarget) || (input.ShowTargetFilter == 0 && !e.ShowTarget))
                        .WhereIf(input.ShowAverageFilter.HasValue && input.ShowAverageFilter > -1, e => (input.ShowAverageFilter == 1 && e.ShowAverage) || (input.ShowAverageFilter == 0 && !e.ShowAverage))
                        .WhereIf(input.ShowValueFilter.HasValue && input.ShowValueFilter > -1, e => (input.ShowValueFilter == 1 && e.ShowValue) || (input.ShowValueFilter == 0 && !e.ShowValue))
                        .WhereIf(input.InvertFilter.HasValue && input.InvertFilter > -1, e => (input.InvertFilter == 1 && e.Invert) || (input.InvertFilter == 0 && !e.Invert));

            var query = (from o in filteredKPIDashboardFilters
                         select new GetKPIDashboardFilterForViewDto()
                         {
                             KPIDashboardFilter = new KPIDashboardFilterDto
                             {
                                 FirstStartDate = o.FirstStartDate,
                                 SecondStartDate = o.SecondStartDate,
                                 FirstEndDate = o.FirstEndDate,
                                 SecondEndDate = o.SecondEndDate,
                                 UserList = o.UserList,
                                 ChartType = o.ChartType,
                                 Frequency = o.Frequency,
                                 FirstKPIId = o.FirstKPIId,
                                 SecondKPIId = o.SecondKPIId,
                                 ShowTarget = o.ShowTarget,
                                 ShowAverage = o.ShowAverage,
                                 ShowValue = o.ShowValue,
                                 ShowCumulative = o.ShowCumulative,
                                 Invert = o.Invert,
                                 Id = o.Id
                             }
                         });

            var kpiDashboardFilterListDtos = await query.ToListAsync();

            return _kpiDashboardFiltersExcelExporter.ExportToFile(kpiDashboardFilterListDtos);
        }

    }
}