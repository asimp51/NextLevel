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
        Task SaveChecklist(InternalAuditPlanChecklistDto checklist, object data);
    }
}