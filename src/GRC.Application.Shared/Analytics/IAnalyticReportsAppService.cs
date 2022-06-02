using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Analytics.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using System.Collections.Generic;


namespace GRC.Analytics
{
    public interface IAnalyticReportsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetAnalyticReportForViewDto>> GetAll(GetAllAnalyticReportsInput input);
		Task<ListResultDto<AnayticsCategoryDto>> GetAllCategory(int id);


		Task<GetAnalyticReportForViewDto> GetAnalyticReportForView(int id);

		Task<GetAnalyticReportForEditOutput> GetAnalyticReportForEdit(EntityDto input);

		Task<object> CreateOrEdit(CreateOrEditAnalyticReportDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetAnalyticReportsToExcel(GetAllAnalyticReportsForExcelInput input);

		
		Task<List<AnalyticReportUserLookupTableDto>> GetAllUserForTableDropdown();
		
		Task<List<AnalyticReportOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown();
		
    }
}