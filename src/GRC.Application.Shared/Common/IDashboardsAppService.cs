using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Common.Dtos;
using GRC.Dto;

namespace GRC.Common
{
    public interface IDashboardsAppService : IApplicationService
    {
        Task<PagedResultDto<GetDashboardForViewDto>> GetAll(GetAllDashboardsInput input);

        Task<GetDashboardForViewDto> GetDashboardForView(int id);

        Task<GetDashboardForEditOutput> GetDashboardForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditDashboardDto input);

        Task Delete(EntityDto input);

        Task<FileDto> GetDashboardsToExcel(GetAllDashboardsForExcelInput input);

    }
}