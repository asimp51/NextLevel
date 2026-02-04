using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.InternalAudit.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using GRC.MRM.Dtos;
using GRC.QMS.InternalAudit.Question.Dtos;
using GRC.QMS.App.InternalAudit.Dtos;
using GRC.Authorization.Users.Dto;
using Microsoft.AspNetCore.Http;

namespace GRC.InternalAudit
{
    public interface IInternalAuditPlansAppService : IApplicationService 
    {
        Task<PagedResultDto<GetInternalAuditPlanForViewDto>> GetAll(GetAllInternalAuditPlansInput input);
        /// <summary>
        /// Get compliant and non-compliant page numbers for Clause-based audits
        /// Returns: CompliantPages (FindingId=1, Green) and NonCompliantPages (FindingId=2, Red)
        /// </summary>
        Task<AnsweredPagesStatusDto> GetAnsweredQuestions(
            int checklistSubClauseId,
            int planId,
            int internalAuditPlanChecklistId, string SubClauseGuid = null);
        /// <summary>
        /// Get compliant and non-compliant page numbers for Process-based audits
        /// Returns: CompliantPages (FindingId=1, Green) and NonCompliantPages (FindingId=2, Red)
        /// </summary>
        Task<AnsweredPagesStatusDto> GetAnsweredQuestionsForProcess(
            int checklistSubClauseId,
            int organizationProcessId,
            int internalAuditPlanChecklistId,
            int planId);

        Task<GetInternalAuditPlanForViewDto> GetInternalAuditPlanForView(int id);

		Task<GetInternalAuditPlanForEditOutput> GetInternalAuditPlanForEdit(EntityDto input);
        Task<GetChecklistQuestionForEditOutput> AddEditQuestion(int id, int ChecklistSubClauseId, int PlanId,
     int InternalAuditPlanChecklistId, string flow = "", int CLC = 1, int PageNumber = 1, string SubClauseGuid = null);

        Task<GetChecklistQuestionForEditOutput> AddEditQuestionByProcess(
            int pageNumber,
            int checklistSubClauseId,
            int organizationProcessId,
            int internalAuditPlanChecklistId,
            int planId);

        Task<AuditQuestionCountsDto> ChecklistProgress(int? ChecklistSubClauseId, int? InternalAuditPlanChecklistId, bool isProcess, bool isOverall, int? OrganizationProcessId);

        Task<CreateOrEditAuditQuestionDto> AuditQuestionProfile(int? Id, int? ChecklistSubClauseId, int? InternalAuditPlanChecklistId, bool IsProcess, int? OrganizationProcessId);

        Task<object> CreateOrEdit(CreateOrEditInternalAuditPlanDto input);
        Task SendAndNotify(EntityDto input);


        Task Delete(EntityDto input);
        Task<IEnumerable<SelectListItem>> UserListWithDepartment();
        Task<IEnumerable<SelectListItem>> Auditor();

        Task<string> MemberedOrganizationUnits(int? id);

        Task<string> MemberedAuditCriteria(int? id);

        Task<IEnumerable<Employee>> UserListWithDepartmentEmail();

        Task<string> UploadAuditPlanDocument(Microsoft.AspNetCore.Http.IFormFile file, string documentFolder);

        Task UpdatePlanWithFileInfo(int planId, InternalAuditPlanFileDto fileDto);

        Task<byte[]> DownloadAuditPlanDocument(string fileUrl);

        Task DeleteAuditPlanFile(int planId);

        /// <summary>
        /// Send email with plan file attachment to selected users
        /// </summary>
        Task SendPlanFileEmail(int planId, List<long> userIds, string emailBody);

        /// <summary>
        /// Get plan file info for the email modal
        /// </summary>
        Task<InternalAuditPlanFileDto> GetPlanFileInfo(int planId);

        Task<object> GetChecklistViewData(int checklistId, int chklistType);

        Task<string> GetMemberedAuditCriteriaNamesForPlan(int scheduleId);
        Task<string> GetMemberedOrganizationUnitNamesForPlan(int scheduleId);
        Task<string> GetCompanyNamesForPlan(int scheduleId);
        Task<long?> GetPlanAuditor(int planId);
        Task<List<long>> GetPlanAuditTeam(int planId);
        Task<List<string>> GetAuditorsNames(int planId);
        Task<List<string>> GetAuditTeamNames(int planId);
        Task<List<UserListDto>> GetAuditorsUserList(int planId);
        Task<List<UserListDto>> GetAuditTeamUserList(int planId);
        Task<List<string>> GetDepartmentsNames(int scheduleId);
        Task<List<string>> GetCriteriaNames(int scheduleId);

        Task<List<GetInternalAuditScheduleForViewDto>> GetAllSchedulesForIndex();
        Task<List<InternalAuditActivityDto>> GetPlanActivities(int planId);
        Task<GetInternalAuditScheduleForViewDto> GetPlanDetails(int planId);
        Task<List<InternalAuditActivityDto>> GetPlanActivitiesForReport(int planId);
        Task<GetInternalAuditScheduleForViewDto> GetAuditPlanReportData(int planId, long? userId, int? tenantId);
        Task<List<OrganizationProcessDto>> GetOrganizationProcessesForChecklist(int checklistId);
        Task UpdateScheduleStatusForNotification(int planId);
        Task<InternalAuditPlanChecklistDto> GetAuditPlanChecklist(int planId);
        Task<object> CheckAuditFinishStatus(int planId, bool isProcess);
        Task<int> InitializePlanChecklist(int auditPlanId, int checklistId, int? auditScheduleId, bool isthere, int? tenantId);

        /// <summary>
        /// Get checklist data for clause-based audit (MainClause -> SubClause -> Questions)
        /// Supports both JSON-based and table-based checklists
        /// </summary>
        Task<GetChecklistByClauseOutput> GetInternalAuditPlanChecklistByClauseData(GetChecklistByClauseInput input);

        /// <summary>
        /// Get checklist data for process-based audit (Department -> Process -> Questions)
        /// Supports both JSON-based and table-based checklists
        /// </summary>
        Task<GetChecklistByProcessOutput> GetInternalAuditPlanChecklistByProcessData(GetChecklistByProcessInput input);
        Task<object> GetChecklistById(int auditPlanId, int checklistType);
        Task SaveChecklist(SaveChecklistInput input);

        // ============================================
        // Audit Communication Methods
        // ============================================

        /// <summary>
        /// Start a new communication thread on an audit question
        /// </summary>
        Task<StartCommunicationOutput> StartCommunication(StartCommunicationInput input);

        /// <summary>
        /// Get all communications for a specific question
        /// </summary>
        Task<GetCommunicationsOutput> GetCommunications(GetCommunicationsInput input);

        /// <summary>
        /// Review and approve/reject file attachments in communication
        /// </summary>
        Task<ReviewFileOutput> ReviewFile(ReviewFileInput input);

        /// <summary>
        /// Resolve question as Compliant or NonCompliant
        /// </summary>
        Task<ResolveQuestionOutput> ResolveQuestion(ResolveQuestionInput input);

        // ============================================
        // ByAudit ViewComponent New Tabs Methods
        // ============================================

        /// <summary>
        /// Get conversation timeline data for Tab 3
        /// Shows department/process hierarchy with conversation threads
        /// </summary>
        Task<ConversationTimelineOutput> GetConversationTimeline(GetConversationTimelineInput input);

        /// <summary>
        /// Get compliance matrix data for Tab 4
        /// Shows summary statistics and detailed matrix table
        /// </summary>
        Task<ComplianceMatrixOutput> GetComplianceMatrix(GetComplianceMatrixInput input);

        /// <summary>
        /// Get kanban board data for Tab 5
        /// Shows questions organized by status columns
        /// </summary>
        Task<KanbanDataOutput> GetKanbanData(GetKanbanDataInput input);

        /// <summary>
        /// Get analytics and charts data for Tab 6
        /// Provides data for visualization
        /// </summary>
        Task<AuditAnalyticsOutput> GetAuditAnalytics(GetAuditAnalyticsInput input);

        /// <summary>
        /// Get risk counts for process activities (for showing risk icons on tabs)
        /// </summary>
        Task<List<ProcessRiskCountDto>> GetProcessRiskCounts(List<string> activityNames);

        /// <summary>
        /// Get detailed risks for a specific activity (for modal display)
        /// </summary>
        Task<List<ProcessRiskDetailDto>> GetRisksByActivity(GetRisksByActivityInput input);

        /// <summary>
        /// Get checklist data for communication modal (lightweight - only JsonData and Type)
        /// </summary>
        Task<ChecklistDataForCommunicationDto> GetChecklistDataForCommunication(int checklistId);

        // ============================================
        // Communication Methods for In-Page Chat Interface
        // ============================================

        /// <summary>
        /// Add a new communication/reply to a question with optional file attachments
        /// </summary>
        Task<CommunicationDto> AddCommunication(AddCommunicationInput input);

        /// <summary>
        /// Approve evidence submitted by auditee
        /// </summary>
        Task ApproveEvidence(ApproveCommunicationInput input);

        /// <summary>
        /// Reject evidence submitted by auditee
        /// </summary>
        Task RejectEvidence(RejectCommunicationInput input);

        /// <summary>
        /// Soft delete a communication message (only sender can delete their own message)
        /// </summary>
        Task DeleteCommunication(DeleteCommunicationInput input);

        // ============================================
        // Finding Evidence Methods for JSON-Based Storage
        // ============================================

        /// <summary>
        /// Upload finding evidence file to Azure Blob Storage and save metadata to JSON
        /// Supports both Type 1 (Clause-based) and Type 2 (Process-based) checklists
        /// </summary>
        Task<FindingFileDto> UploadFindingFile(UploadFindingFileInput input);

        /// <summary>
        /// Upload multiple finding evidence files
        /// </summary>
        Task<List<FindingFileDto>> UploadMultipleFindingFiles(int checklistId, string questionGuid, string findingGuid, List<IFormFile> files);

        /// <summary>
        /// Delete finding file from Azure Blob Storage and JSON
        /// </summary>
        Task DeleteFindingFile(int checklistId, string questionGuid, string findingGuid, string filePath);

        /// <summary>
        /// Get SAS URL for communication file download/view
        /// </summary>
        Task<CommunicationFileDownloadOutput> GetCommunicationFileUrl(string filePath);

        /// <summary>
        /// Download communication file content from Azure Blob Storage
        /// </summary>
        Task<CommunicationFileContentOutput> DownloadCommunicationFile(string filePath);
    }
}