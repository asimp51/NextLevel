using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Common.Dtos;
using GRC.Dto;
using System.Collections.Generic;

namespace GRC.Common
{
    public interface IReportsAppService : IApplicationService
    {
        Task<PagedResultDto<GetReportForViewDto>> GetAll(GetAllReportsInput input);

        Task<GetReportForViewDto> GetReportForView(int id);

        Task<GetReportForEditOutput> GetReportForEdit(EntityDto input);
        Task<List<GetReportForViewDto>> GetAll();
        Task<object> CreateOrEdit(CreateOrEditReportDto input);

        Task Delete(EntityDto input);

        Task<FileDto> GetReportsToExcel(GetAllReportsForExcelInput input);

        Task<List<ReportUserLookupTableDto>> GetAllUserForTableDropdown();

    }
}