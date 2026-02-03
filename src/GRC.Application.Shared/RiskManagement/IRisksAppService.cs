using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.RiskManagement.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using GRC.OrganizationContext.Dtos;
using Microsoft.AspNetCore.Mvc.Rendering;
using GRC.MRM.Dtos;
using GRC.Common.Dtos;

namespace GRC.RiskManagement
{
    public interface IRisksAppService : IApplicationService
    {
        Task<PagedResultDto<GetRiskForViewDto>> GetAll(GetAllRisksInput input);

        /// <summary>
        /// Gets all escalated enterprise risks from RiskHazards table
        /// </summary>
        Task<PagedResultDto<GetEnterpriseRiskForViewDto>> GetAllEnterpriseRisks(GetAllEnterpriseRisksInput input);

        Task<GetReportForViewDto> GetReport();
        Task<GetRiskForViewDto> GetRiskForView(int id);
        Task<GetRiskForViewDto> GetRiskDashboardData(int riskId);
		Task<GetRiskForViewDto> GetRiskReport(int? id);
        Task<List<RiskDto>> GetNewRiskReport(int? Id);

        Task<dynamic> ByRiskDepartmentCount();

		Task<IEnumerable<Employee>> UserListWithDepartment();

		Task<GetRiskForViewDto> RiskRegister(int[] id);
        

        Task<GetRiskForEditOutput> GetRiskForEdit(EntityDto input);
        Task<GetRiskForEditOutput> GetProjectRiskForEdit(EntityDto input);


        Task<object> CreateOrEdit(CreateOrEditRiskDto input);
		Task<dynamic> GetRiskAssessment(int id);
		Task<dynamic> RiskTypeByBaseRiskReport(int id);

		Task<dynamic> ResidualeRiskChartForReport(int id);

		Task<dynamic> BaseRiskChartForReport(int id);
		Task<dynamic> RiskByRiskTypeCount(int RiskId);


        Task Delete(EntityDto input);

		Task<FileDto> GetRisksToExcel(GetAllRisksForExcelInput input);


        Task<IEnumerable<SelectListItem>> GetAllOrganizationUnitForTableDropdown();
		Task<List<ContextIssueIssueTypeLookupTableDto>> GetAllIssueTypeForTableDropdown();

		Task<List<ContextIssueIssueCategoryLookupTableDto>> GetAllIssueCategoryForTableDropdown();
        Task<GetReportForViewDto> GetTestTReport();
        Task<List<RiskAssessmentTypeDto>> GetAllRiskTypeForTableDropdown();
        Task<List<RiskDepartmentDto>> GetAllDepartmentForTableDropdown();
        Task<List<RiskAutoCodeDto>> GetAllRiskAutoCodeForTableDropdown();

        /// <summary>
        /// Exports a Risk Assessment to Word document format
        /// </summary>
        Task<FileDto> ExportRiskAssessmentToWord(int riskId);

        /// <summary>
        /// Exports a Risk Assessment to PDF document format
        /// </summary>
        Task<FileDto> ExportRiskAssessmentToPdf(int riskId);
    }
}