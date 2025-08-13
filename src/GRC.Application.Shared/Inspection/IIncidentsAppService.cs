using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Inspection.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using GRC.MRM.Dtos;
using Microsoft.AspNetCore.Http;
using GRC.DocumentControl.Dtos;
using GRC.Authorization.Users.Dto;
using GRC.InternalAudit.Dtos;

namespace GRC.Inspection
{
    public interface IIncidentsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetIncidentForViewDto>> GetAll(GetAllIncidentsInput input);
        Task<string> UploadDocument(IFormFile files, string documentFolder);
        Task<List<DocumentManagementUserLookupTableDto>> GetSelectedUserForDM(int Id);
        Task<List<IncidentReportViewModel>> GetIncidentReport(int id);
        Task<List<UserEditDto>> GetIncidentUsers(int? id);
        Task<GetIncidentForViewDto> GetIncidentForView(int id);
        Task UpdateFive(CreateOrEditIncidentDto input);
        Task<bool> ShowHideClosure(int? id);
        Task<GetIncidentForEditOutput> GetIncidentForEdit(EntityDto input);

		Task<object> CreateOrEdit(CreateOrEditIncidentDto1 input);
        Task<int> MakeFolder(int? Id);
         Task<Tuple<Byte[], string>> DownloadDocument(string url);

        Task<bool> DeleteDocument(string Uri);
        Task Delete(EntityDto input);

		Task<FileDto> GetIncidentsToExcel(GetAllIncidentsForExcelInput input);

        Task<IEnumerable<Employee>> UserListWithDepartment();

		Task<List<IncidentUserLookupTableDto1>> GetAllUserForTableDropdown();


		Task<List<IncidentIncidentCategoryLookupTableDto>> GetAllIncidentCategoryForTableDropdown();
		
		Task<List<IncidentIncidentSubCategoryLookupTableDto>> GetAllIncidentSubCategoryForTableDropdown(int id);
		Task<List<IncidentFileDto>> GetFilesInSubfolder(string directoryName);
        Task<List<IncidentFileDto>> GetIncidentFiles(int? id);

        Task<List<IncidentIncidentAnalysisLookupTableDto>> GetAllIncidentAnalysisForTableDropdown();
		
		Task<List<IncidentIncidentTreatmentLookupTableDto>> GetAllIncidentTreatmentForTableDropdown();

        Task<IEnumerable<SelectListItem>> GetAllOrganizationUnitForTableDropdown();
        Task<List<IncidentIncidentUnsafeConditionLookupTableDto>> GetAllIncidentPossibleCauseForTableDropdown();

        Task<List<IncidentIncidentUnsafeConditionLookupTableDto>> GetAllIncidentUnsafeConditionForTableDropdown();
		Task<List<IncidentIncidentUnsafeConditionLookupTableDto>> GetAllEnvironmentConditionForTableDropdown();

		Task<List<IncidentIncidentUnsafePeopleLookupTableDto>> GetAllIncidentUnsafePeopleForTableDropdown();
		
		Task<List<IncidentIncidentPreventionLookupTableDto>> GetAllIncidentPreventionForTableDropdown();
        Task<List<IncidentReportViewModel>> GetIncidentByReport(int? id);
        Task<IncidentGeneralInfoReport> generaInformationIncident(int? id);
        Task<IncidentReportViewDto> GetIncidentReportView(int id);
        Task<List<CreateOrEditIncidentVehicleDto>> GetVehicles(int incidentId);

        Task<dynamic> DMCategoryByDepartmentChart();
        Task<dynamic> DMTypeByDepartmentChart();

        Task<dynamic> IncidentByDepartmentChart();
        Task<dynamic> IncidentByType();
        // Task<List<DepartmentIncidentCount>> IncidentByDepartmentChart();
        Task<dynamic> GetMonthlyIncidentCounts();
        Task<dynamic> GetIncidentCategoryCounts();
        Task<dynamic> GetTotalIncidentCountsBySite();
        Task<dynamic> GetTotalIncidentCountsByShift();
        Task<dynamic> GetTotalIncidentCountsByClassification();
        Task<dynamic> GetIncidentTaskCountsByStatus();

        Task<GetIncidentCountAndPercentageDto> GetIncidentDashboard();
        Task<GetIncidentCountAndPercentageDto> IncidentfilterData(string filterType);
        Task<GetIncidentCountAndPercentageDto> IncidentOpenfilterData(string openfilter);
        Task<GetIncidentCountAndPercentageDto> IncidentLwdfilterData(string lwdfilter);
        Task<dynamic> GetIncidentTrend(string timeRange);
        Task<dynamic> GetIncidentCategory(string incidentcategory);
        Task<dynamic> GetIncidentCountBySite(string incidentSite);
        Task<dynamic> GetIncidentCountByShift(string incidentShift);
        Task<dynamic> GetIncidentCountByClassification(string incidentClassification);
        Task<dynamic> GetIncidentCountByStatus(string incidentStatus);
        Task<List<DepartmentDto>> GetIncidentDepartment();
        Task<dynamic> GetIncidentCountByDepartment(string incidentDepartment);

    }
}