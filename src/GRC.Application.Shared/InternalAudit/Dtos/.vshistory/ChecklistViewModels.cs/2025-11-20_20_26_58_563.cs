using System.Collections.Generic;

namespace GRC.InternalAudit.Dtos
{
    public class MastersDto
    {
        public string MasterName { get; set; }
        public int MasterId { get; set; }
        public string MasterGuid { get; set; } // For JSON-based checklists
        public List<ClausesDto> Clauses { get; set; }
    }

    public class ClausesDto
    {
        public string ClauseName { get; set; }
        public int ClauseId { get; set; }
        public string ClauseGuid { get; set; } // For JSON-based checklists
        public List<QuesDto> Questions { get; set; }
    }

    public class QuesDto
    {
        public string Question { get; set; }
        public int QId { get; set; }
        public string QuestionGuid { get; set; } // For JSON-based checklists

        // Audit Answer Data (stored within JSON)
        public int? FindingId { get; set; } // 1=Compliant, 2=NonCompliant, 3=NotAudited, 4=NotApplicable
        public string Description { get; set; } // Audit response/notes
        public string FilePath { get; set; } // Attached file path
        public bool ReportFinding { get; set; } // Whether to report as finding

        // Audit Finding Data (stored within JSON)
        public AuditFindingDataDto Finding { get; set; } // Embedded finding data
    }

    // Embedded audit finding data for JSON storage
    public class AuditFindingDataDto
    {
        public string FindingGuid { get; set; } // Unique ID for the finding
        public string FindingDescription { get; set; }
        public string RootCause { get; set; }
        public string CorrectiveAction { get; set; }
        public string PreventiveAction { get; set; }
        public int? Severity { get; set; }
        public System.DateTime? DueDate { get; set; }
        public int? AssignedToUserId { get; set; }
        public string Status { get; set; } // Open, Closed, InProgress
        public System.DateTime? CreatedDate { get; set; }
        public System.DateTime? ClosedDate { get; set; }
    }

    public class OrganizationPDto
    {
        public List<ClausesDto> SubClause { get; set; }
        public string ProcessName { get; set; }
        public int ProcessId { get; set; }
        public int PlanchecklistId { get; set; }
    }

    // Input DTO for GetInternalAuditPlanChecklistByProcessData
    public class GetChecklistByProcessInput
    {
        public int? AuditPlanId { get; set; }
        public int? ChecklistId { get; set; }
        public int? AuditScheduleId { get; set; }
        public string DepartmentIds { get; set; } // Comma-separated department IDs
        public bool IsThere { get; set; }
    }

    // Output DTO for GetInternalAuditPlanChecklistByProcessData
    public class GetChecklistByProcessOutput
    {
        public List<DepartmentDto> Data1 { get; set; }

        public List<OrganizationPDto> Data { get; set; }
        public int InternalAuditChecklistId { get; set; }
        public int? InternalAuditPlanId { get; set; }
        public int? AuditScheduleId { get; set; }
        public int ChecklistType { get; set; }
    }

    // Input DTO for GetInternalAuditPlanChecklistByClauseData
    public class GetChecklistByClauseInput
    {
        public int? AuditPlanId { get; set; }
        public int? ChecklistId { get; set; }
        public int? AuditScheduleId { get; set; }
        public bool IsThere { get; set; }
    }

    // Output DTO for GetInternalAuditPlanChecklistByClauseData
    public class GetChecklistByClauseOutput
    {
        public List<MastersDto> Data { get; set; }
        public int InternalAuditChecklistId { get; set; }
        public int? InternalAuditPlanId { get; set; }
        public int? AuditScheduleId { get; set; }
        public int ChecklistType { get; set; }
    }
}
