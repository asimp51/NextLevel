using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.InternalAudit.Dtos;
using GRC.Dto;
using GRC.RiskManagement.Dtos;
using System.Collections.Generic;
using GRC.Common.Dtos;
using GRC.Inspection.Dtos;
using Microsoft.AspNetCore.Mvc.Rendering;
using GRC.MRM.Dtos;
using GRC.LookUps.Dtos;


namespace GRC.InternalAudit
{
    public interface IInternalAuditSchedulesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetInternalAuditScheduleForViewDto>> GetAll(GetAllInternalAuditSchedulesInput input);
        Task<GetReportForViewDto> GetReport();
        Task<List<IncidentFileDto>> GetFilesInSubfolder(string directoryName);

        Task<GetInternalAuditScheduleForViewDto> GetInternalAuditScheduleForView(int id);

		Task<GetInternalAuditScheduleForEditOutput> GetInternalAuditScheduleForEdit(EntityDto input);
        Task<AuditReportTypeDataViewModel> GetAuditReport(int Id,int Type);

        Task<object> CreateOrEdit(CreateOrEditInternalAuditScheduleDto input);
        Task<dynamic> GetByAudit(int? planId);
        Task<dynamic> GetByClause(int? planId);
        Task<dynamic> GetByOrganizationProcess(int? planId);

        Task<dynamic> AuditByDepartmentChart();
        Task<dynamic> AuditChartYTD();
        Task<dynamic> AuditCount();
        Task<dynamic> AuditCountByStatus();

        Task<dynamic> ByAuditFindingClassification();
        Task<dynamic> ByAuditFindingClassificationChart();

        Task Delete(EntityDto input);

        /// <summary>
        /// Archive an internal audit schedule
        /// </summary>
        Task ArchiveAudit(EntityDto input);

        /// <summary>
        /// Unarchive an internal audit schedule
        /// </summary>
        Task UnarchiveAudit(EntityDto input);

		Task<FileDto> GetInternalAuditSchedulesToExcel(GetAllInternalAuditSchedulesForExcelInput input);

        Task<GetReportForViewDto> GetTestReport();
        Task<IEnumerable<SelectListItem>> GetAllOrganizationUnitForTableDropdown();
        Task<IEnumerable<Employee>> UserListWithDepartment();
        Task<AuditReportTypeDataViewModel> GetInternalAuditScheduleForViewDateWise(DateTime? fdate, DateTime? todate, long? departmentIds, int? auditCriteriaIds);

        Task<bool> IsUserAuditorOrMR(long userId);
        Task<List<LTAuditCriteriaLTAuditTypeLookupTableDto>> GetAuditCriteriasByType(int auditTypeId);
        Task<List<int>> GetMemberedAuditCriteria(int scheduleId);
        Task<List<long>> GetMemberedOrganizationUnits(int scheduleId);
        Task<AuditReportFilterDataDto> GetAuditReportFilterData();

        // NEW METHODS FOR AUDIT SCHEDULE ENHANCEMENTS
        Task<List<LTAuditTypeDto>> GetAllAuditTypes();
        Task<AuditScheduleViewModelDataDto> GetAuditScheduleViewModelData(int? id);
        Task<List<CreateOrEditInternalAuditScheduleDto>> CreateMultipleFromTemplate(CreateMultipleAuditsInput input);
        Task<AuditTemplateDataDto> GetAuditTemplateData(EntityDto input);

        // Audit Schedule Calendar Methods
        Task<AuditScheduleCalendarOutput> GetScheduleCalendarData(GetScheduleCalendarInput input);

        // Audit Schedule Approval Methods
        Task<GenerateSchedulePdfOutput> SendScheduleForApproval(SendScheduleForApprovalInput input);
        Task<PagedResultDto<AuditScheduleApprovalHistoryDto>> GetApprovalHistory(GetAuditScheduleApprovalHistoryInput input);

        // Audit Intelligent Hub Methods
        Task<AuditHubFilterDataDto> GetAuditHubFilterData();
        Task<List<AuditHubListItemDto>> GetAuditHubList(GetAuditHubListInput input);
        Task<AuditHubSelectionDto> GetAuditHubSelection(int scheduleId);
        Task<AuditHubTeamDto> GetAuditHubTeam(int scheduleId);
        Task<AuditHubNonconformitiesDto> GetAuditHubNonconformities(int scheduleId);
        Task<AuditHubOFIsDto> GetAuditHubOFIs(int scheduleId);
        Task<AuditHubMaturityDto> GetAuditHubMaturity(int scheduleId);
        Task<AuditHubSummaryDto> GetAuditHubSummary(int scheduleId);
        Task<AuditHubStatsDto> GetAuditHubStats(int scheduleId);
        Task<AuditHubRiskDto> GetAuditHubRisk(int scheduleId);
        Task<AuditHubRecommendationsDto> GetAuditHubRecommendations(int scheduleId);
        Task<AuditHubTimelineDto> GetAuditHubTimeline(int scheduleId);
        Task<AuditHubCompareDto> GetAuditHubCompare(int scheduleId);
    }
}