using System;
using System.Collections.Generic;
using GRC.WorkManagement.Dtos;

namespace GRC.InternalAudit.Dtos
{
    /// <summary>
    /// DTO for Audit Schedule Calendar view
    /// </summary>
    public class AuditScheduleCalendarDto
    {
        public int Id { get; set; }
        public string AutoCode { get; set; }
        public int? Status { get; set; }
        public string StatusName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string AuditScope { get; set; }
        public string AuditCriteria { get; set; }
        public int? AuditTypeId { get; set; }
        public string AuditTypeName { get; set; }
        public List<AuditTeamMemberDto> AuditTeam { get; set; }

        public AuditScheduleCalendarDto()
        {
            AuditTeam = new List<AuditTeamMemberDto>();
        }
    }

    /// <summary>
    /// DTO for Audit Team Member
    /// </summary>
    public class AuditTeamMemberDto
    {
        public long UserId { get; set; }
        public string Name { get; set; }
        public string Initials { get; set; }
    }

    /// <summary>
    /// Input DTO for getting schedule calendar data
    /// </summary>
    public class GetScheduleCalendarInput
    {
        public int? AuditTypeId { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
    }

    /// <summary>
    /// Output DTO for grouped calendar data by month
    /// </summary>
    public class AuditScheduleCalendarOutput
    {
        public List<AuditScheduleCalendarDto> Schedules { get; set; }
        public int TotalCount { get; set; }

        public AuditScheduleCalendarOutput()
        {
            Schedules = new List<AuditScheduleCalendarDto>();
        }
    }

    /// <summary>
    /// Input DTO for generating Audit Schedule PDF
    /// </summary>
    public class GenerateSchedulePdfInput
    {
        public int? AuditTypeId { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string CompanyLogoUrl { get; set; }
        public string ReportTitle { get; set; }
    }

    /// <summary>
    /// Output DTO for generated PDF file
    /// </summary>
    public class GenerateSchedulePdfOutput
    {
        public string FilePath { get; set; }
        public string FileName { get; set; }
        public int ProjectFileId { get; set; }
    }

    /// <summary>
    /// Input DTO for sending Audit Schedule for approval
    /// </summary>
    public class SendScheduleForApprovalInput
    {
        public int? AuditTypeId { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string CompanyLogoUrl { get; set; }
        public string ReportTitle { get; set; }
        public WorkflowDefinitionDto WorkflowDefinition { get; set; }
    }

    /// <summary>
    /// Output DTO for Audit Schedule approval history
    /// </summary>
    public class AuditScheduleApprovalHistoryDto
    {
        public int Id { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public DateTime CreationTime { get; set; }
        public string CreatorUserName { get; set; }
        public long? CreatorUserId { get; set; }
        public int? ResolutionStatus { get; set; }
        public string ResolutionStatusName { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public string ApprovalNote { get; set; }
    }

    /// <summary>
    /// Input DTO for getting audit schedule approval history
    /// </summary>
    public class GetAuditScheduleApprovalHistoryInput
    {
        public string Filter { get; set; }
        public int MaxResultCount { get; set; } = 10;
        public int SkipCount { get; set; } = 0;
        public string Sorting { get; set; }
    }
}
