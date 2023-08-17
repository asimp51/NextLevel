using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.KPIManagement.Dtos;
using GRC.Dto;

namespace GRC.KPIManagement
{
    public interface IKPIDashboardFiltersAppService : IApplicationService
    {
        Task<PagedResultDto<GetKPIDashboardFilterForViewDto>> GetAll(GetAllKPIDashboardFiltersInput input);

        Task<GetKPIDashboardFilterForViewDto> GetKPIDashboardFilterForView(int id);

        Task<GetKPIDashboardFilterForEditOutput> GetKPIDashboardFilterForEdit(string WidgetGuid);

        Task CreateOrEdit(CreateOrEditKPIDashboardFilterDto input);

        Task Delete(EntityDto input);

        Task<FileDto> GetKPIDashboardFiltersToExcel(GetAllKPIDashboardFiltersForExcelInput input);

    }
}