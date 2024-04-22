using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.Common.Exporting;
using GRC.Common.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.UI;
using GRC.Storage;

namespace GRC.Common
{
    public class DashboardsAppService : GRCAppServiceBase, IDashboardsAppService
    {
        private readonly IRepository<Dashboard> _dashboardRepository;
        private readonly IDashboardsExcelExporter _dashboardsExcelExporter;

        public DashboardsAppService(IRepository<Dashboard> dashboardRepository, IDashboardsExcelExporter dashboardsExcelExporter)
        {
            _dashboardRepository = dashboardRepository;
            _dashboardsExcelExporter = dashboardsExcelExporter;

        }

        public async Task<PagedResultDto<GetDashboardForViewDto>> GetAll(GetAllDashboardsInput input)
        {

            var filteredDashboards = _dashboardRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Name.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter), e => e.Name == input.NameFilter);

            var pagedAndFilteredDashboards = filteredDashboards
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var dashboards = from o in pagedAndFilteredDashboards
                             select new
                             {

                                 o.Name,
                                 Id = o.Id
                             };

            var totalCount = await filteredDashboards.CountAsync();

            var dbList = await dashboards.ToListAsync();
            var results = new List<GetDashboardForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetDashboardForViewDto()
                {
                    Dashboard = new DashboardDto
                    {

                        Name = o.Name,
                        Id = o.Id,
                    }
                };

                results.Add(res);
            }

            return new PagedResultDto<GetDashboardForViewDto>(
                totalCount,
                results
            );

        }

        public async Task<GetDashboardForViewDto> GetDashboardForView(int id)
        {
            var dashboard = await _dashboardRepository.GetAsync(id);

            var output = new GetDashboardForViewDto { Dashboard = ObjectMapper.Map<DashboardDto>(dashboard) };

            return output;
        }

        public async Task<GetDashboardForEditOutput> GetDashboardForEdit(EntityDto input)
        {
            var dashboard = await _dashboardRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetDashboardForEditOutput { Dashboard = ObjectMapper.Map<CreateOrEditDashboardDto>(dashboard) };

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditDashboardDto input)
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

        protected virtual async Task Create(CreateOrEditDashboardDto input)
        {
            var dashboard = ObjectMapper.Map<Dashboard>(input);

            if (AbpSession.TenantId != null)
            {
                dashboard.TenantId = (int?)AbpSession.TenantId;
            }

            await _dashboardRepository.InsertAsync(dashboard);

        }

        protected virtual async Task Update(CreateOrEditDashboardDto input)
        {
            var dashboard = await _dashboardRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, dashboard);

        }

        public async Task Delete(EntityDto input)
        {
            await _dashboardRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetDashboardsToExcel(GetAllDashboardsForExcelInput input)
        {

            var filteredDashboards = _dashboardRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Name.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter), e => e.Name == input.NameFilter);

            var query = (from o in filteredDashboards
                         select new GetDashboardForViewDto()
                         {
                             Dashboard = new DashboardDto
                             {
                                 Name = o.Name,
                                 Id = o.Id
                             }
                         });

            var dashboardListDtos = await query.ToListAsync();

            return _dashboardsExcelExporter.ExportToFile(dashboardListDtos);
        }

    }
}