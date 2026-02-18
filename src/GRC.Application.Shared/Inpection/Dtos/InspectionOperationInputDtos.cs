using System;
using System.Collections.Generic;

namespace GRC.Inpection.Dtos
{
    /// <summary>
    /// DTO for vendor lookup in dropdowns
    /// </summary>
    public class VendorLookupDto
    {
        public int Id { get; set; }
        public string SupplierName { get; set; }
        public string PrimaryEmail { get; set; }
        public string PrimaryContactPerson { get; set; }
        public string PrimaryPhone { get; set; }
        public string Location { get; set; }
        public string Services { get; set; }
    }

    /// <summary>
    /// Input for updating question finding (creates NC if Non-Compliant)
    /// </summary>
    public class UpdateQuestionFindingInput
    {
        public int InspectionId { get; set; }
        public string QuestionId { get; set; }
        public int FindingId { get; set; } // 1=Compliant, 2=NC, 3=N/A, 4=Not Audited
        public string Description { get; set; }

        // NC details (required when FindingId = 2)
        public string NcTitle { get; set; }
        public string NcDescription { get; set; }
        public string Location { get; set; }
    }

    /// <summary>
    /// Input for sending NC to external vendor
    /// </summary>
    public class SendToExternalInput
    {
        public int InspectionId { get; set; }
        public string NcId { get; set; }
        public int? VendorId { get; set; }
        public string VendorName { get; set; }
        public string VendorEmail { get; set; }
        public List<string> AdditionalEmails { get; set; } = new List<string>();
        public string Message { get; set; } // Optional message to include
        public DateTime? DueDate { get; set; } // Due date for vendor response
        public int ExpiryDays { get; set; } = 7; // Default 7 days for token expiry
        public bool RequiresRootCause { get; set; } = true;
    }

    /// <summary>
    /// Input for updating inspection JSON data (sent in request body to avoid URL length limits)
    /// </summary>
    public class UpdateInspectionJsonDataInput
    {
        public int InspectionId { get; set; }
        public string JsonData { get; set; }
    }

    /// <summary>
    /// Input for sending question to external vendors (creates unique token per vendor)
    /// </summary>
    public class SendToExternalForQuestionInput
    {
        public int InspectionId { get; set; }
        public string QuestionId { get; set; }
        public List<VendorSelectionDto> Vendors { get; set; } = new List<VendorSelectionDto>();
        public string Message { get; set; }
        public DateTime? DueDate { get; set; }
        public int ExpiryDays { get; set; } = 7;
    }

    /// <summary>
    /// Vendor selection for external question access
    /// </summary>
    public class VendorSelectionDto
    {
        public int VendorId { get; set; }
        public string VendorName { get; set; }
        public string VendorEmail { get; set; }
    }

    /// <summary>
    /// Input for adding communication message
    /// </summary>
    public class AddCommunicationInput
    {
        public int InspectionId { get; set; }
        public string NcId { get; set; }
        public string QuestionId { get; set; } // Question-level communication (when no NC)
        public string Message { get; set; }
        public string ParentId { get; set; } // For threaded replies
        public List<string> AttachmentIds { get; set; } = new List<string>();
        public List<long> UserIds { get; set; } = new List<long>(); // Internal user IDs
        public List<int> VendorIds { get; set; } = new List<int>(); // External vendor IDs
        public int? VendorId { get; set; } // Single vendor context (for per-vendor thread)
        public DateTime? DueDate { get; set; }

        // File references (already uploaded to blob by controller, just metadata here)
        public List<CommFileDto> Files { get; set; } = new List<CommFileDto>();

        // For external users (token-based access)
        public bool IsExternal { get; set; }
        public string AccessToken { get; set; }
        public string ExternalUserName { get; set; }
        public string ExternalUserEmail { get; set; }
    }

    /// <summary>
    /// Input for deleting a communication message (soft delete)
    /// </summary>
    public class DeleteCommunicationInput
    {
        public int InspectionId { get; set; }
        public string NcId { get; set; }
        public string CommunicationId { get; set; }

        // For external users (token-based access)
        public bool IsExternal { get; set; }
        public string AccessToken { get; set; }
    }

    /// <summary>
    /// Input for uploading evidence file
    /// </summary>
    public class UploadEvidenceInput
    {
        public int InspectionId { get; set; }
        public string NcId { get; set; }
        public string FileName { get; set; }
        public string FileType { get; set; }
        public string ContentType { get; set; }
        public long FileSize { get; set; }
        public byte[] FileContent { get; set; } // File bytes for Azure upload
        public string Base64Content { get; set; } // Alternative: Base64 encoded

        // For external users
        public bool UploadedByExternal { get; set; }
        public string AccessToken { get; set; }
        public string ExternalUserName { get; set; }
        public string ExternalUserEmail { get; set; }
    }

    /// <summary>
    /// Input for accepting or rejecting evidence
    /// </summary>
    public class ReviewEvidenceInput
    {
        public int InspectionId { get; set; }
        public string NcId { get; set; }
        public string FileId { get; set; }
        public bool Accept { get; set; } // true = Accept, false = Reject
        public string Comment { get; set; } // Required for rejection
    }

    /// <summary>
    /// Input for submitting root cause analysis
    /// </summary>
    public class SubmitRootCauseInput
    {
        public int InspectionId { get; set; }
        public string NcId { get; set; }

        // 4 Text Areas
        public string ImmediateCause { get; set; }
        public string UnderlyingCause { get; set; }
        public string CorrectiveAction { get; set; }
        public string PreventiveAction { get; set; }

        // For external users
        public bool IsExternalSubmission { get; set; }
        public string AccessToken { get; set; }
        public string ExternalUserName { get; set; }
        public string ExternalUserEmail { get; set; }
    }

    /// <summary>
    /// Input for approving or rejecting root cause
    /// </summary>
    public class ReviewRootCauseInput
    {
        public int InspectionId { get; set; }
        public string NcId { get; set; }
        public bool Approve { get; set; } // true = Approve, false = Reject
        public string Comment { get; set; } // Required for rejection
    }

    /// <summary>
    /// Input for changing NC status
    /// </summary>
    public class ChangeNcStatusInput
    {
        public int InspectionId { get; set; }
        public string NcId { get; set; }
        public int NewStatus { get; set; } // 1=Open, 2=InProgress, 3=Closed
        public string Comment { get; set; }
    }

    /// <summary>
    /// Input for closing NC
    /// </summary>
    public class CloseNcInput
    {
        public int InspectionId { get; set; }
        public string NcId { get; set; }
        public string ClosureComment { get; set; }
    }

    /// <summary>
    /// Input for updating NC title and description
    /// </summary>
    public class UpdateNonConformityInput
    {
        public int InspectionId { get; set; }
        public string NcId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
    }

    /// <summary>
    /// Input for sending NC to internal user
    /// </summary>
    public class SendToInternalInput
    {
        public int InspectionId { get; set; }
        public string NcId { get; set; }
        public List<string> AssignedUserIds { get; set; } = new List<string>(); // UserId from Employee
        public List<string> AssignedUserNames { get; set; } = new List<string>(); // FullName
        public string Message { get; set; }
        public DateTime? DueDate { get; set; }
        public bool RequiresRootCause { get; set; } = true;
    }

    /// <summary>
    /// Input for external user accessing via token
    /// </summary>
    public class ExternalAccessInput
    {
        public string AccessToken { get; set; }
    }

    /// <summary>
    /// Output for external access validation
    /// </summary>
    public class ExternalAccessOutput
    {
        public bool IsValid { get; set; }
        public bool IsExpired { get; set; }
        public string ErrorMessage { get; set; }

        public int InspectionId { get; set; }
        public string InspectionTitle { get; set; }
        public string NcId { get; set; }
        public NonConformityDto NonConformity { get; set; }
        public bool RequiresRootCause { get; set; }

        public string VendorName { get; set; }
        public DateTime? ExpiresAt { get; set; }

        // Question-level external access fields
        public bool IsQuestionLevel { get; set; }
        public string QuestionId { get; set; }
        public string QuestionText { get; set; }
        public int? VendorId { get; set; }
        public string Message { get; set; } // Message from inspector
    }

    /// <summary>
    /// Output for inspection dashboard in expanded row
    /// </summary>
    public class InspectionDashboardDto
    {
        public int InspectionId { get; set; }
        public string InspectionTitle { get; set; }
        public DateTime InspectionDate { get; set; }
        public string InspectorName { get; set; }

        // Statistics
        public int TotalQuestions { get; set; }
        public int CompliantCount { get; set; }
        public int NonCompliantCount { get; set; }
        public int NotApplicableCount { get; set; }
        public int NotAuditedCount { get; set; }
        public int AnsweredCount { get; set; }

        public decimal ComplianceRate { get; set; } // Percentage
        public decimal ProgressRate { get; set; } // Percentage

        // Non-Conformities summary
        public int OpenNcCount { get; set; }
        public int InProgressNcCount { get; set; }
        public int ClosedNcCount { get; set; }

        // External actions
        public int PendingExternalCount { get; set; }
        public int PendingEvidenceReviewCount { get; set; }
    }

    /// <summary>
    /// Output for NC list with card display
    /// </summary>
    public class NonConformityListItemDto
    {
        public string NcId { get; set; }
        public string QuestionId { get; set; }
        public string QuestionText { get; set; }  // The actual question text (read-only)
        public string Title { get; set; }  // NC Title (editable)
        public string Description { get; set; }  // NC Description (editable)
        public string Location { get; set; }
        public DateTime ReportedAt { get; set; }
        public string ReportedBy { get; set; }
        public int Status { get; set; }
        public string StatusText { get; set; }

        // External info
        public bool HasExternalAccess { get; set; }
        public string VendorName { get; set; }
        public string ExternalMessage { get; set; }
        public DateTime? ExternalDueDate { get; set; }
        public int UnreadCommunicationCount { get; set; }
        public int PendingEvidenceCount { get; set; }

        // Latest external feedback (for card display)
        public string LatestExternalFeedback { get; set; }
        public DateTime? LatestExternalFeedbackAt { get; set; }

        // Internal info
        public bool HasInternalAccess { get; set; }
        public List<string> AssignedUserIds { get; set; } = new List<string>();
        public List<string> AssignedUserNames { get; set; } = new List<string>();
        public string InternalMessage { get; set; }
        public DateTime? InternalDueDate { get; set; }

        // Root Cause info
        public bool RequiresRootCause { get; set; }
        public int RootCauseStatus { get; set; } // 0=NotStarted, 1=Pending, 2=Approved, 3=Rejected
        public string RootCauseStatusText { get; set; }
    }

    /// <summary>
    /// Output for communication list
    /// </summary>
    public class CommunicationListDto
    {
        public string NcId { get; set; }
        public string NcTitle { get; set; }
        public List<CommunicationDto> Communications { get; set; } = new List<CommunicationDto>();
    }

    /// <summary>
    /// Output for files list with accept/reject status
    /// </summary>
    public class FileEvidenceListDto
    {
        public int InspectionId { get; set; }
        public List<FileEvidenceWithNcDto> Files { get; set; } = new List<FileEvidenceWithNcDto>();
    }

    /// <summary>
    /// File evidence with NC reference
    /// </summary>
    public class FileEvidenceWithNcDto : FileEvidenceDto
    {
        public string NcId { get; set; }
        public string NcTitle { get; set; }
    }

    /// <summary>
    /// Output for audit trail
    /// </summary>
    public class AuditTrailListDto
    {
        public int InspectionId { get; set; }
        public string NcId { get; set; } // Optional filter
        public List<AuditTrailEntryDto> Entries { get; set; } = new List<AuditTrailEntryDto>();
    }

    /// <summary>
    /// DTO for a question-level external access entry (one per vendor per question)
    /// </summary>
    public class QuestionExternalAccessDto
    {
        public string Id { get; set; }
        public int VendorId { get; set; }
        public string VendorName { get; set; }
        public string VendorEmail { get; set; }
        public string AccessToken { get; set; }
        public string Message { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? SentAt { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public string SentBy { get; set; }
        public long? SentByUserId { get; set; }
    }

    #region Checklist Question Pagination DTOs

    /// <summary>
    /// Input for getting checklist question with pagination
    /// </summary>
    public class GetChecklistQuestionInput
    {
        public int InspectionId { get; set; }
        public int TitleIndex { get; set; } = 0;
        public int SubtitleIndex { get; set; } = 0;
        public int PageNumber { get; set; } = 1;
    }

    /// <summary>
    /// Output for checklist question with pagination info (like Audit)
    /// </summary>
    public class GetChecklistQuestionForEditOutput
    {
        public int InspectionId { get; set; }
        public string InspectionTitle { get; set; }
        public DateTime InspectionDate { get; set; }
        public string InspectionType { get; set; }
        public string InspectionLocation { get; set; }
        public string Department { get; set; }
        public string ChecklistName { get; set; }

        // Question data
        public string QuestionId { get; set; }
        public string QuestionGuid { get; set; }
        public string Question { get; set; }
        public string TitleName { get; set; }
        public string SubtitleName { get; set; }
        public int TitleIndex { get; set; }
        public int SubtitleIndex { get; set; }
        public int QuestionIndex { get; set; }

        // Answer data
        public int? FindingId { get; set; }
        public string Description { get; set; }
        public bool ReportFinding { get; set; }
        public string NcId { get; set; } // If NC exists for this question

        // Pagination
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public bool HasPrevious { get; set; }
        public bool HasNext { get; set; }

        // Progress
        public int AnsweredCount { get; set; }
        public int TotalQuestions { get; set; }
        public decimal CompletionPercent { get; set; }

        // Color-coded pages status
        public AnsweredPagesStatusDto AnsweredPagesStatus { get; set; }
    }

    /// <summary>
    /// Input for saving checklist answer (auto-save on navigation)
    /// </summary>
    public class SaveChecklistAnswerInput
    {
        public int InspectionId { get; set; }
        public string QuestionId { get; set; }
        public int? FindingId { get; set; } // 1=Compliant, 2=NonCompliant, 3=NotAudited, 4=N/A
        public string Description { get; set; }
        public bool ReportFinding { get; set; } // Auto-create NC when true and FindingId=2
    }

    /// <summary>
    /// Output for save answer result
    /// </summary>
    public class SaveChecklistAnswerOutput
    {
        public bool Success { get; set; }
        public string NcId { get; set; } // NC ID if created
        public bool NcCreated { get; set; }
        public string Message { get; set; }
    }

    /// <summary>
    /// Output for answered pages by finding status (for color-coded pagination)
    /// </summary>
    public class AnsweredPagesStatusDto
    {
        public List<int> CompliantPages { get; set; } = new List<int>(); // Green - FindingId = 1
        public List<int> NonCompliantPages { get; set; } = new List<int>(); // Red - FindingId = 2
        public List<int> NotApplicablePages { get; set; } = new List<int>(); // Blue - FindingId = 4
        public List<int> NotAuditedPages { get; set; } = new List<int>(); // Yellow - FindingId = 3
        // Unanswered pages = all pages not in any of the above lists (Gray)
    }

    /// <summary>
    /// Output for inspection completion status (for completion warning)
    /// </summary>
    public class InspectionCompletionStatusDto
    {
        public int InspectionId { get; set; }
        public int TotalQuestions { get; set; }
        public int AnsweredQuestions { get; set; }
        public int UnansweredQuestions { get; set; }
        public bool CanComplete { get; set; }
        public string Message { get; set; }
    }

    /// <summary>
    /// Input for completing inspection
    /// </summary>
    public class CompleteInspectionInput
    {
        public int InspectionId { get; set; }
        public bool ForceComplete { get; set; } // Complete even with unanswered questions
    }

    /// <summary>
    /// Output for complete inspection result
    /// </summary>
    public class CompleteInspectionOutput
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public int? NewStatus { get; set; }
    }

    /// <summary>
    /// Input for uploading general inspection file
    /// </summary>
    public class UploadInspectionFileInput
    {
        public int InspectionId { get; set; }
        public string FileName { get; set; }
        public string FileType { get; set; }
        public string ContentType { get; set; }
        public long FileSize { get; set; }
        public byte[] FileContent { get; set; }
        public string Base64Content { get; set; }
    }

    /// <summary>
    /// Output for inspection file (consolidated DTO for both general files and checklist question files)
    /// </summary>
    public class InspectionFileDto
    {
        public string Id { get; set; }
        public string FileGuid { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public string BlobUrl { get; set; }
        public string FileExtension { get; set; }
        public string FileType { get; set; }
        public string ContentType { get; set; }
        public long FileSize { get; set; }
        public string UploadedBy { get; set; }
        public long? UploadedByUserId { get; set; }
        public DateTime? UploadedAt { get; set; }
    }

    /// <summary>
    /// Input for deleting inspection file
    /// </summary>
    public class DeleteInspectionFileInput
    {
        public int InspectionId { get; set; }
        public string FileId { get; set; }
        public string FileName { get; set; }
    }

    #endregion
}
