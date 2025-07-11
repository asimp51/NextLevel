using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.CAR.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using GRC.MRM.Dtos;
using Microsoft.AspNetCore.Http;
using GRC.Inspection.Dtos;

namespace GRC.CAR
{
    public interface ICorrectiveActionsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetCorrectiveActionForViewDto>> GetAll(GetAllCorrectiveActionsInput input);
        Task<PagedResultDto<GetCorrectiveActionForViewDto>> GetAllIncident(GetAllCorrectiveActionsInput input);

        Task<GetCorrectiveActionForViewDto> GetCorrectiveActionForView(int id);
		Task<GetCorrectiveActionForEditOutput> GetCorrectiveActionForEdit(EntityDto input);
        Task<GetCorrectiveActionForEditOutput> GetCorrectiveActionForEditRisk(EntityDto input);

        Task<object> CreateOrEdit(CreateOrEditCorrectiveActionDto input);
		Task UpdateFive(CreateOrEditCorrectiveActionDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetCorrectiveActionsToExcel(GetAllCorrectiveActionsForExcelInput input);

		
		Task<List<CorrectiveActionNCSourceLookupTableDto>> GetAllNCSourceForTableDropdown();
		Task<int> MakeFolder(int Id);
	    Task<Tuple<Byte[], string>> DownloadDocument(string url);

        Task<bool> DeleteDocument(string Uri);
        Task<List<CorrectiveActionInternalAuditScheduleLookupTableDto>> GetAllInternalAuditScheduleForTableDropdown();
		Task<IEnumerable<Employee>> UserListWithDepartment();
		Task<IEnumerable<Employee>> UserListWithDepartments();
        Task<string> UploadDocument(IFormFile files, string documentFolder);
		
		Task<List<CorrectiveActionDocumentManagementLookupTableDto>> GetAllDocumentManagementForTableDropdown();
        Task<IEnumerable<SelectListItem>> GetAllOrganizationUnitForTableDropdown();

        Task<IEnumerable<SelectListItem>> GetAllUserForTableDropdown();
		Task<List<CorrectiveActionUserLookupTableDto>> GetAllUserWithoutForTableDropdown();

		Task<List<CorrectiveActionUserLookupTableDto>> GetAllFindingDropdown(int id);

        Task<List<IncidentFileDto>> GetFilesInSubfolder(string directoryName);

        Task<dynamic> CARByDepartmentChart();
		Task<dynamic> CARChartYTD();
		Task<dynamic> CARCountByStatus();
		Task<dynamic> ByCARCategoryChart();
		Task<dynamic> ByCARSourceChart();
		Task<dynamic> ByCARCountBySource();

		Task<dynamic> CARStatusByDepartmentChart();

		Task<dynamic> CARCategoryByDepartmentChart();

		Task<dynamic> CARIssuanceByMonth();

		Task<dynamic> CARIssuanceByMonthByDepartment();

		Task<GetCorrectiveActionReportDto> GetCorrectiveActionForReport(EntityDto input);
		Task<GetCorrectiveActionDropdownName> GetCorrectiveActionDropdownName(EntityDto input);
        Task<CreateOrEditCorrectiveActionDto> GetCorrectiveAction(int id);
		Task<List<CorrectiveActionInternalAuditScheduleLookupTableDto>> GetAllInternalAuditScheduleForTableDropdown1();
        Task<List<CorrectiveActionFinding>> GetExistingFinding(int id);
    }
}