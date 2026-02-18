using System;
using System.Collections.Generic;

namespace GRC.Inpection.Dtos
{
    /// <summary>
    /// Root structure for Inspection Checklist JSON
    /// </summary>
    public class InspectionChecklistJsonDto
    {
        public List<InspectionTitleDto> Titles { get; set; } = new List<InspectionTitleDto>();
        public List<AuditTrailEntryDto> AuditTrail { get; set; } = new List<AuditTrailEntryDto>();
    }

    /// <summary>
    /// Title section in checklist
    /// </summary>
    public class InspectionTitleDto
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public int Order { get; set; }
        public List<InspectionSubtitleDto> Subtitles { get; set; } = new List<InspectionSubtitleDto>();
    }

    /// <summary>
    /// Subtitle section in checklist
    /// </summary>
    public class InspectionSubtitleDto
    {
        public string Id { get; set; }
        public string Subtitle { get; set; }
        public int Order { get; set; }
        public List<InspectionQuestionDto> Questions { get; set; } = new List<InspectionQuestionDto>();
    }

    /// <summary>
    /// Question with finding and non-conformity
    /// </summary>
    public class InspectionQuestionDto
    {
        public string Id { get; set; }
        public string Question { get; set; }
        public int Order { get; set; }

        // Finding: 1=Compliant, 2=Non-Compliant, 3=Not Applicable, 4=Not Audited
        public int? FindingId { get; set; }
        public string Description { get; set; }
        public string InspectedBy { get; set; }
        public DateTime? InspectedAt { get; set; }

        // Non-Conformity (only when FindingId = 2)
        public NonConformityDto NonConformity { get; set; }
    }

    /// <summary>
    /// Non-Conformity details linked to a question
    /// </summary>
    public class NonConformityDto
    {
        public string NcId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Location { get; set; }
        public DateTime ReportedAt { get; set; }
        public string ReportedBy { get; set; }
        public long? ReportedByUserId { get; set; }

        // Status: 1=Open, 2=InProgress, 3=Closed
        public int Status { get; set; } = 1;
        public DateTime? ClosedAt { get; set; }
        public string ClosedBy { get; set; }
        public long? ClosedByUserId { get; set; }
        public string ClosureComment { get; set; }

        // External Access
        public ExternalAccessDto ExternalAccess { get; set; }

        // Internal Access (for internal user assignment)
        public InternalAccessDto InternalAccess { get; set; }

        // Communications
        public List<CommunicationDto> Communications { get; set; } = new List<CommunicationDto>();

        // Files/Evidence (metadata only - actual files in Azure Blob)
        public List<FileEvidenceDto> Files { get; set; } = new List<FileEvidenceDto>();

        // Root Cause Analysis
        public RootCauseDto RootCause { get; set; }
    }

    /// <summary>
    /// External access configuration for vendor communication
    /// </summary>
    public class ExternalAccessDto
    {
        public string Id { get; set; } // GUID for unique identification
        public int? VendorId { get; set; }
        public string VendorName { get; set; }
        public string VendorEmail { get; set; }
        public List<string> AdditionalEmails { get; set; } = new List<string>();
        public string Message { get; set; } // Message to vendor
        public DateTime? DueDate { get; set; } // Due date for response
        public string AccessToken { get; set; }
        public DateTime? SentAt { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public DateTime? LastAccessedAt { get; set; }
        public string SentBy { get; set; }
        public long? SentByUserId { get; set; }
    }

    /// <summary>
    /// Internal access configuration for internal user assignment
    /// </summary>
    public class InternalAccessDto
    {
        public string Id { get; set; } // GUID for unique identification
        public List<string> AssignedUserIds { get; set; } = new List<string>();
        public List<string> AssignedUserNames { get; set; } = new List<string>();
        public string Message { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? SentAt { get; set; }
        public string SentBy { get; set; }
        public long? SentByUserId { get; set; }
        public DateTime? LastAccessedAt { get; set; }
    }

    /// <summary>
    /// Communication message in a thread
    /// </summary>
    public class CommunicationDto
    {
        public string Id { get; set; }
        public long? UserId { get; set; }
        public string UserName { get; set; }
        public string UserEmail { get; set; }
        public bool IsExternal { get; set; }
        public string Message { get; set; }
        public DateTime Timestamp { get; set; }
        public List<string> AttachmentIds { get; set; } = new List<string>();
        public string ParentId { get; set; } // For threaded replies
        public bool IsRead { get; set; }
        public DateTime? ReadAt { get; set; }

        // File attachments
        public List<CommFileDto> Files { get; set; } = new List<CommFileDto>();

        // Status (approve/reject)
        public bool IsApproved { get; set; }
        public bool IsRejected { get; set; }

        // Soft delete
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
        public long? DeletedByUserId { get; set; }
    }

    /// <summary>
    /// File attachment on a communication message
    /// </summary>
    public class CommFileDto
    {
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public string FileExtension { get; set; }
        public long FileSize { get; set; }
    }

    /// <summary>
    /// File/Evidence metadata (actual file stored in Azure Blob)
    /// </summary>
    public class FileEvidenceDto
    {
        public string Id { get; set; }
        public string FileName { get; set; }
        public string BlobUrl { get; set; }
        public string FileType { get; set; }
        public long FileSize { get; set; }

        public string UploadedBy { get; set; }
        public long? UploadedByUserId { get; set; }
        public bool IsExternal { get; set; }
        public DateTime UploadedAt { get; set; }

        // Accept/Reject workflow
        // Status: 1=Pending, 2=Accepted, 3=Rejected
        public int Status { get; set; } = 1;
        public string ReviewedBy { get; set; }
        public long? ReviewedByUserId { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public string ReviewComment { get; set; } // Reason for rejection
    }

    /// <summary>
    /// Root Cause Analysis with 4 text areas
    /// </summary>
    public class RootCauseDto
    {
        public string Id { get; set; } // GUID for unique identification

        // 4 Main Text Areas
        public string ImmediateCause { get; set; }
        public string UnderlyingCause { get; set; }
        public string CorrectiveAction { get; set; }
        public string PreventiveAction { get; set; }

        // Submission info
        public string SubmittedBy { get; set; }
        public long? SubmittedByUserId { get; set; }
        public bool IsExternalSubmission { get; set; }
        public DateTime? SubmittedAt { get; set; }

        // Approval workflow
        // Status: 0=NotStarted, 1=Pending, 2=Approved, 3=Rejected
        public int Status { get; set; }
        public string ApprovedBy { get; set; }
        public long? ApprovedByUserId { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public string RejectedBy { get; set; }
        public long? RejectedByUserId { get; set; }
        public DateTime? RejectedAt { get; set; }
        public string RejectionReason { get; set; }
    }

    /// <summary>
    /// Audit trail entry for tracking all changes
    /// </summary>
    public class AuditTrailEntryDto
    {
        public string Id { get; set; }
        public string Action { get; set; }
        public string NcId { get; set; }
        public string QuestionId { get; set; }
        public string FileId { get; set; }
        public DateTime Timestamp { get; set; }
        public long? UserId { get; set; }
        public string UserName { get; set; }
        public bool IsExternal { get; set; }
        public string Details { get; set; }
        public string OldValue { get; set; }
        public string NewValue { get; set; }
        public Dictionary<string, object> Metadata { get; set; } = new Dictionary<string, object>();
    }

    /// <summary>
    /// Audit trail action types
    /// </summary>
    public static class AuditTrailActions
    {
        // Non-Conformity actions
        public const string NC_CREATED = "NC_CREATED";
        public const string NC_STATUS_CHANGED = "NC_STATUS_CHANGED";
        public const string NC_CLOSED = "NC_CLOSED";
        public const string NC_UPDATED = "NC_UPDATED";

        // External access actions
        public const string EXTERNAL_ACCESS_SENT = "EXTERNAL_ACCESS_SENT";
        public const string EXTERNAL_ACCESS_OPENED = "EXTERNAL_ACCESS_OPENED";
        public const string EXTERNAL_ACCESS_EXPIRED = "EXTERNAL_ACCESS_EXPIRED";
        public const string EXTERNAL_ACCESS_EXTENDED = "EXTERNAL_ACCESS_EXTENDED";

        // Internal access actions
        public const string INTERNAL_ACCESS_SENT = "INTERNAL_ACCESS_SENT";
        public const string INTERNAL_ACCESS_OPENED = "INTERNAL_ACCESS_OPENED";

        // Communication actions
        public const string COMMUNICATION_ADDED = "COMMUNICATION_ADDED";
        public const string COMMUNICATION_EDITED = "COMMUNICATION_EDITED";
        public const string COMMUNICATION_DELETED = "COMMUNICATION_DELETED";

        // Evidence/File actions
        public const string EVIDENCE_UPLOADED = "EVIDENCE_UPLOADED";
        public const string EVIDENCE_ACCEPTED = "EVIDENCE_ACCEPTED";
        public const string EVIDENCE_REJECTED = "EVIDENCE_REJECTED";
        public const string EVIDENCE_DELETED = "EVIDENCE_DELETED";

        // Root cause actions
        public const string ROOT_CAUSE_SUBMITTED = "ROOT_CAUSE_SUBMITTED";
        public const string ROOT_CAUSE_UPDATED = "ROOT_CAUSE_UPDATED";
        public const string ROOT_CAUSE_APPROVED = "ROOT_CAUSE_APPROVED";
        public const string ROOT_CAUSE_REJECTED = "ROOT_CAUSE_REJECTED";

        // Finding actions
        public const string FINDING_CHANGED = "FINDING_CHANGED";
    }

    /// <summary>
    /// Non-Conformity status enum
    /// </summary>
    public static class NcStatus
    {
        public const int Open = 1;
        public const int InProgress = 2;
        public const int Closed = 3;
    }

    /// <summary>
    /// File evidence status enum
    /// </summary>
    public static class FileEvidenceStatus
    {
        public const int Pending = 1;
        public const int Accepted = 2;
        public const int Rejected = 3;
    }

    /// <summary>
    /// Root cause status enum
    /// </summary>
    public static class RootCauseStatus
    {
        public const int NotStarted = 0;
        public const int Pending = 1;
        public const int Approved = 2;
        public const int Rejected = 3;
    }

    /// <summary>
    /// Finding type enum
    /// </summary>
    public static class FindingType
    {
        public const int Compliant = 1;
        public const int NonCompliant = 2;
        public const int NotApplicable = 3;
        public const int NotAudited = 4;
    }
}
