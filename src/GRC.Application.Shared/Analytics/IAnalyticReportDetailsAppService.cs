using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Analytics.Dtos;
using GRC.Dto;
using System.Collections.Generic;


namespace GRC.Analytics
{
    public interface IAnalyticReportDetailsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetAnalyticReportDetailForViewDto>> GetAll(GetAllAnalyticReportDetailsInput input);

        Task<GetAnalyticReportDetailForViewDto> GetAnalyticReportDetailForView(int id);

		Task<GetAnalyticReportDetailForEditOutput> GetAnalyticReportDetailForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditAnalyticReportDetailDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetAnalyticReportDetailsToExcel(GetAllAnalyticReportDetailsForExcelInput input);

		
		Task<List<AnalyticReportDetailAnalyticReportLookupTableDto>> GetAllAnalyticReportForTableDropdown();
		
		Task<PagedResultDto<AnalyticReportDetailAnayticsCategoryLookupTableDto>> GetAllAnayticsCategoryForLookupTable(GetAllForLookupTableInput input);
		
    }
}