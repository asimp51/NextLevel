using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using GRC.QMS.App.InternalAudit.Dtos; // For InternalAuditPlanChecklistDto

namespace GRC.InternalAudit.Dtos
{
    public class MastersDto
    {
        [JsonProperty("mainClause")]
        public string MasterName { get; set; }

        [JsonProperty("id")]
        public int MasterId { get; set; }

        [JsonProperty("guid")]
        public string MasterGuid { get; set; } // For JSON-based checklists

        [JsonProperty("subClauses")]
        public List<ClausesDto> Clauses { get; set; }
    }

    public class ClausesDto
    {
        [JsonProperty("subClause")]
        public string ClauseName { get; set; }

        [JsonProperty("id")]
        public int ClauseId { get; set; }

        [JsonProperty("guid")]
        public string ClauseGuid { get; set; } // For JSON-based checklists

        [JsonProperty("questions")]
        public List<QuesDto> Questions { get; set; }
    }

    public class QuesDto
    {
        [JsonProperty("question")]
        public string Question { get; set; }

        [JsonProperty("id")]
        public int QId { get; set; }

        [JsonProperty("guid")]
        public string QuestionGuid { get; set; } // For JSON-based checklists

        // Audit Answer Data (stored within JSON)
        [JsonProperty("findingId", NullValueHandling = NullValueHandling.Ignore)]
        public int? FindingId { get; set; } // 1=Compliant, 2=NonCompliant, 3=NotAudited, 4=NotApplicable

        [JsonProperty("description", NullValueHandling = NullValueHandling.Ignore)]
        public string Description { get; set; } // Audit response/notes

        [JsonProperty("filePath", NullValueHandling = NullValueHandling.Ignore)]
        public string FilePath { get; set; } // Keep for backward compatibility (database-based)

        [JsonProperty("reportFinding", NullValueHandling = NullValueHandling.Ignore)]
        public bool ReportFinding { get; set; } // Whether to report as finding

        // NEW: Multiple files at question level (for JSON-based checklists)
        [JsonProperty("files", NullValueHandling = NullValueHandling.Ignore)]
        public List<CommunicationFileDto> Files { get; set; }

        // NEW: Communication thread at question level (for JSON-based checklists)
        [JsonProperty("communications", NullValueHandling = NullValueHandling.Ignore)]
        public List<CommunicationDto> Communications { get; set; }

        // Audit Finding Data (stored within JSON)
        [JsonProperty("finding", NullValueHandling = NullValueHandling.Ignore)]
        public AuditFindingDataDto Finding { get; set; } // Keep for backward compatibility

        // NEW: Multiple findings per question (for JSON-based checklists)
        [JsonProperty("findings", NullValueHandling = NullValueHandling.Ignore)]
        public List<AuditFindingDataDto> Findings { get; set; }

        // Legacy field for migration (if your existing JSON has isClauseSelected)
        [JsonProperty("isClauseSelected", NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsClauseSelected { get; set; }

        // Status Properties
        [JsonProperty("currentStatus")]
        public string CurrentStatus { get; set; } // "NotStarted", "AwaitingResponse", "InDiscussion", "Compliant", "NonCompliant", "Resolved"

        [JsonProperty("statusHistory", NullValueHandling = NullValueHandling.Ignore)]
        public List<StatusHistoryDto> StatusHistory { get; set; }

        // Resolution
        [JsonProperty("resolvedBy", NullValueHandling = NullValueHandling.Ignore)]
        public string ResolvedBy { get; set; }

        [JsonProperty("resolvedDate", NullValueHandling = NullValueHandling.Ignore)]
        public DateTime? ResolvedDate { get; set; }

        [JsonProperty("resolutionType", NullValueHandling = NullValueHandling.Ignore)]
        public string ResolutionType { get; set; } // "Accepted", "Rejected"

        // Audit Trail Fields (for JSON-based checklists - question level tracking)
        [JsonProperty("createdBy", NullValueHandling = NullValueHandling.Ignore)]
        public long? CreatedBy { get; set; } // User ID who created/answered this question

        [JsonProperty("createdByName", NullValueHandling = NullValueHandling.Ignore)]
        public string CreatedByName { get; set; } // User name for display

        [JsonProperty("createdOn", NullValueHandling = NullValueHandling.Ignore)]
        public DateTime? CreatedOn { get; set; } // When the question was answered

        [JsonProperty("lastModifiedBy", NullValueHandling = NullValueHandling.Ignore)]
        public long? LastModifiedBy { get; set; } // User ID who last modified

        [JsonProperty("lastModifiedByName", NullValueHandling = NullValueHandling.Ignore)]
        public string LastModifiedByName { get; set; } // User name for display

        [JsonProperty("lastModifiedOn", NullValueHandling = NullValueHandling.Ignore)]
        public DateTime? LastModifiedOn { get; set; } // Last modification date

        public QuesDto()
        {
            Communications = new List<CommunicationDto>();
            Files = new List<CommunicationFileDto>();
            StatusHistory = new List<StatusHistoryDto>();
        }


    }

    public class StatusHistoryDto
    {
        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("changedBy")]
        public string ChangedBy { get; set; }

        [JsonProperty("changedDate")]
        public DateTime ChangedDate { get; set; }

        [JsonProperty("notes", NullValueHandling = NullValueHandling.Ignore)]
        public string Notes { get; set; }
    }


    // Embedded audit finding data for JSON storage
    // Matches the AuditFinding entity structure
    public class AuditFindingDataDto
    {
        public string FindingGuid { get; set; } // Unique ID for the finding

        // Keep old fields for backward compatibility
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

        // NEW: Fields matching database AuditFinding entity
        public int? Standard { get; set; } // Audit Criteria ID
        public string Requirement { get; set; }
        public string NCStatement { get; set; } // NC Statement field - matches database field
        public string Finding { get; set; }
        public string Evidence { get; set; }
        public int? Classification { get; set; } // 1=Major NC, 2=Minor NC, 4=To be determined
        public int? StatusId { get; set; } // Finding status ID
        public string StatusName { get; set; }
        public long? CreatedUserId { get; set; }
        public string CreatedByName { get; set; }
        public System.DateTime? LastModifiedDate { get; set; }
        public long? LastModifiedUserId { get; set; }
        public string LastModifiedByName { get; set; }

        // NEW: Multiple files at finding level
        public List<FindingFileDto> Files { get; set; }
      



        public string FilePath { get; set; }




        public int? InternalAuditPlanId { get; set; }
        public int? InternalAuditChecklistId { get; set; }



        public int? OrganizationProcessId { get; set; }

        public long? OrganizationUnitId { get; set; }

        public int? isReportRefresh { get; set; }
    }

    public class OrganizationPDto
    {
        [JsonProperty("subClauses")]
        public List<ClausesDto> SubClause { get; set; }

        [JsonProperty("processName")]
        public string ProcessName { get; set; }

        [JsonProperty("processId")]
        public int ProcessId { get; set; }

        [JsonProperty("planChecklistId")]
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

    // File DTO for question-level files
    public class QuestionFileDto
    {
        public string FileGuid { get; set; }
        public string FilePath { get; set; } // Blob path: Auditplan/{planId}/Question/{questionGuid}/{fileName}
        public string FileName { get; set; }
        public string FileExtension { get; set; }
        public string ContentType { get; set; }
        public int? FileSize { get; set; }
        public System.DateTime? UploadedDate { get; set; }
        public long? UploadedBy { get; set; }
        public string UploadedByName { get; set; }
    }

    // File DTO for finding-level files
    public class FindingFileDto
    {
        public string FileGuid { get; set; }
        public string FilePath { get; set; } // Blob path: Auditplan/{planId}/Question/{questionGuid}/Finding/{fileName}
        public string FileName { get; set; }
        public string FileExtension { get; set; }
        public string ContentType { get; set; }
        public int? FileSize { get; set; }
        public System.DateTime? UploadedDate { get; set; }
        public long? UploadedBy { get; set; }
        public string UploadedByName { get; set; }
    }

    // Communication/Chat DTO for question-level discussions
    public class CommunicationDto
    {
        [JsonProperty("chatGuid")]
        public string ChatGuid { get; set; }

        [JsonProperty("receiverId")]
        public long? ReceiverId { get; set; } // Nullable - can be broadcast message
        [JsonProperty("receiverName")]
        public string ReceiverName { get; set; }
        [JsonProperty("isRead")]
        public bool IsRead { get; set; }
        [JsonProperty("isApproved")]
        public bool? IsApproved { get; set; }
        [JsonProperty("isRejected")]
        public bool? IsRejected { get; set; }
        [JsonProperty("createdDate")]
        public System.DateTime CreatedDate { get; set; }
        [JsonProperty("approvedDate")]
        public System.DateTime? ApprovedDate { get; set; }
        [JsonProperty("rejectedDate")]
        public System.DateTime? RejectedDate { get; set; }
        [JsonProperty("isEdited")]
        public bool IsEdited { get; set; }
        [JsonProperty("editedDate")]
        public System.DateTime? EditedDate { get; set; }

        // Files attached to this communication
        [JsonProperty("files", NullValueHandling = NullValueHandling.Ignore)]
        public List<CommunicationFileDto> Files { get; set; }
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("senderId")]
        public long? SenderId { get; set; }

        [JsonProperty("senderName")]
        public string SenderName { get; set; }

        [JsonProperty("senderRole")]
        public string SenderRole { get; set; } // "Auditor", "Auditee", "Reviewer"

        [JsonProperty("sentDate")]
        public DateTime SentDate { get; set; }

        [JsonProperty("isFileAttached")]
        public bool IsFileAttached { get; set; }

        [JsonProperty("fileApprovalStatus", NullValueHandling = NullValueHandling.Ignore)]
        public string FileApprovalStatus { get; set; } // "Pending", "Approved", "Rejected"

        [JsonProperty("fileReviewDate", NullValueHandling = NullValueHandling.Ignore)]
        public DateTime? FileReviewDate { get; set; }

        [JsonProperty("fileReviewedBy", NullValueHandling = NullValueHandling.Ignore)]
        public string FileReviewedBy { get; set; }

        [JsonProperty("attachments", NullValueHandling = NullValueHandling.Ignore)]
        public List<CommunicationFileDto> Attachments { get; set; }

        // Soft delete properties - message is hidden but not removed from storage
        [JsonProperty("isDeleted")]
        public bool IsDeleted { get; set; }

        [JsonProperty("deletedDate", NullValueHandling = NullValueHandling.Ignore)]
        public DateTime? DeletedDate { get; set; }

        [JsonProperty("deletedBy", NullValueHandling = NullValueHandling.Ignore)]
        public long? DeletedBy { get; set; }

        public CommunicationDto()
        {
            Attachments = new List<CommunicationFileDto>();
        }

    }

    // File DTO for communication files
    public class CommunicationFileDto
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("fileGuid")]
        public string FileGuid { get; set; }

        [JsonProperty("fileName")]
        public string FileName { get; set; }

        [JsonProperty("filePath")]
        public string FilePath { get; set; } // Blob path: Auditplan/{planId}/Question/{questionGuid}/Communication/{chatGuid}/{fileName}

        [JsonProperty("fileExtension")]
        public string FileExtension { get; set; }

        [JsonProperty("fileType")]
        public string FileType { get; set; }

        [JsonProperty("contentType")]
        public string ContentType { get; set; }

        [JsonProperty("fileSize")]
        public int? FileSize { get; set; }

        [JsonProperty("uploadDate")]
        public DateTime? UploadedDate { get; set; }

        [JsonProperty("uploadedBy")]
        public long? UploadedBy { get; set; }

        [JsonProperty("uploadedByName")]
        public string UploadedByName { get; set; }

        [JsonProperty("approvalStatus")]
        public string ApprovalStatus { get; set; } // "Pending", "Approved", "Rejected"

        [JsonProperty("reviewedBy", NullValueHandling = NullValueHandling.Ignore)]
        public string ReviewedBy { get; set; }

        [JsonProperty("reviewDate", NullValueHandling = NullValueHandling.Ignore)]
        public DateTime? ReviewDate { get; set; }

        [JsonProperty("rejectionReason", NullValueHandling = NullValueHandling.Ignore)]
        public string RejectionReason { get; set; }
    }

    /// <summary>
    /// Wrapper DTO for SaveChecklist API method
    /// Fixes ABP error: "Only one complex type allowed as argument to a controller action"
    /// </summary>
    public class SaveChecklistInput
    {
        /// <summary>
        /// The checklist entity data (Id, InternalAuditPlanId, ChecklistId, Type)
        /// </summary>
        public InternalAuditPlanChecklistDto Checklist { get; set; }

        /// <summary>
        /// The JSON data object containing clauses, questions, and communications
        /// This can be ChecklistData (clause-based) or ProcessChecklistData (process-based)
        /// </summary>
        public object Data { get; set; }
    }
}
