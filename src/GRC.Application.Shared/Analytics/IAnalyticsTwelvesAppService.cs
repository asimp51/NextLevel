using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Analytics.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using GRC.MRM.Dtos;

namespace GRC.Analytics
{
    public interface IAnalyticsTwelvesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetAnalyticsTwelveForViewDto>> GetAll(GetAllAnalyticsTwelvesInput input);
        Task<PagedResultDto<GetAnalyticsTwelveForViewDto>> GetAllForProject(GetAllAnalyticsTwelvesInput input);

        Task<GetAnalyticsTwelveForViewDto> GetAnalyticsTwelveForView(int id);
        
                            Task<GetAnalyticsTwelveForEditOutput> GetProjectAnalyticsTwelveForEdit(EntityDto input);

        Task<GetAnalyticsTwelveForEditOutput> GetAnalyticsTwelveForEdit(EntityDto input);

		Task<object> CreateOrEdit(CreateOrEditAnalyticsTwelveDto input);
		Task<IEnumerable<Employee>> UserListWithDepartment();

		Task Delete(EntityDto input);

		Task<FileDto> GetAnalyticsTwelvesToExcel(GetAllAnalyticsTwelvesForExcelInput input);

		
		Task<List<AnalyticsTwelveUserLookupTableDto>> GetAllUserForTableDropdown();
		
		Task<List<AnalyticsTwelveOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown();
		
		Task<List<AnalyticsTwelveHSESiteLookupTableDto>> GetAllHSESiteForTableDropdown();
		
		Task<List<AnalyticsTwelveAnalyticReportLookupTableDto>> GetAllAnalyticReportForTableDropdown();
		Task<List<AnalyticsTwelveAnalyticReportLookupTableDto>> GetAllAnalyticForTableDropdown();

		Task<dynamic> GetReportTemplate(int Id);


	}
}