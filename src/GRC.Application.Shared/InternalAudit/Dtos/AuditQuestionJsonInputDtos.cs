using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;

namespace GRC.InternalAudit.Dtos
{
    // ============================================
    // File Upload Input DTOs
    // ============================================

    /// <summary>
    /// Input for uploading files to question level
    /// Path: Auditplan/{planId}/Question/{questionGuid}/{fileName}
    /// </summary>
    public class UploadQuestionFileInput
    {
        public int InternalAuditPlanChecklistId { get; set; }
        public int InternalAuditPlanId { get; set; }
        public string QuestionGuid { get; set; }
        public IFormFile File { get; set; }
    }

    /// <summary>
    /// Input for uploading files to finding level
    /// Path: Auditplan/{planId}/Question/{questionGuid}/Finding/{fileName}
    /// </summary>
    public class UploadFindingFileInput
    {
        public int InternalAuditPlanChecklistId { get; set; }
        public int InternalAuditPlanId { get; set; }
        public string QuestionGuid { get; set; }
        public string FindingGuid { get; set; }
        public IFormFile File { get; set; }
    }

    /// <summary>
    /// Input for uploading files to communication level
    /// Path: Auditplan/{planId}/Question/{questionGuid}/Communication/{chatGuid}/{fileName}
    /// </summary>
    public class UploadCommunicationFileInput
    {
        public int InternalAuditPlanChecklistId { get; set; }
        public int InternalAuditPlanId { get; set; }
        public string QuestionGuid { get; set; }
        public string ChatGuid { get; set; }
        public IFormFile File { get; set; }
    }

    // ============================================
    // File Delete Input DTOs
    // ============================================

    /// <summary>
    /// Input for deleting question file (hard delete from blob + JSON)
    /// </summary>
    public class DeleteQuestionFileInput
    {
        public int InternalAuditPlanChecklistId { get; set; }
        public string QuestionGuid { get; set; }
        public string FileGuid { get; set; }
        public string FilePath { get; set; } // Blob path to delete
    }

    /// <summary>
    /// Input for deleting finding file (hard delete from blob + JSON)
    /// </summary>
    public class DeleteFindingFileInput
    {
        public int InternalAuditPlanChecklistId { get; set; }
        public string QuestionGuid { get; set; }
        public string FindingGuid { get; set; }
        public string FileGuid { get; set; }
        public string FilePath { get; set; } // Blob path to delete
    }

    /// <summary>
    /// Input for deleting communication file (hard delete from blob + JSON)
    /// </summary>
    public class DeleteCommunicationFileInput
    {
        public int InternalAuditPlanChecklistId { get; set; }
        public string QuestionGuid { get; set; }
        public string ChatGuid { get; set; }
        public string FileGuid { get; set; }
        public string FilePath { get; set; } // Blob path to delete
    }

    // ============================================
    // Communication Input DTOs
    // ============================================

    /// <summary>
    /// Input for adding a new communication message
    /// </summary>
    public class AddCommunicationInput
    {
        public int InternalAuditPlanChecklistId { get; set; }
        public string QuestionGuid { get; set; }
        public long? ReceiverId { get; set; } // Nullable for broadcast messages
        public string Message { get; set; }
        public List<IFormFile> Files { get; set; } // Optional file attachments
    }

    /// <summary>
    /// Input for editing an existing communication message
    /// </summary>
    public class EditCommunicationInput
    {
        public int InternalAuditPlanChecklistId { get; set; }
        public string QuestionGuid { get; set; }
        public string ChatGuid { get; set; }
        public string Message { get; set; }
    }

    /// <summary>
    /// Input for deleting a communication message (hard delete)
    /// </summary>
    public class DeleteCommunicationInput
    {
        public int InternalAuditPlanChecklistId { get; set; }
        public string QuestionGuid { get; set; }
        public string ChatGuid { get; set; }
    }

    /// <summary>
    /// Input for marking communication as read
    /// </summary>
    public class MarkCommunicationAsReadInput
    {
        public int InternalAuditPlanChecklistId { get; set; }
        public string QuestionGuid { get; set; }
        public string ChatGuid { get; set; }
    }

    /// <summary>
    /// Input for approving a communication
    /// </summary>
    public class ApproveCommunicationInput
    {
        public int InternalAuditPlanChecklistId { get; set; }
        public string QuestionGuid { get; set; }
        public string ChatGuid { get; set; }
    }

    /// <summary>
    /// Input for rejecting a communication
    /// </summary>
    public class RejectCommunicationInput
    {
        public int InternalAuditPlanChecklistId { get; set; }
        public string QuestionGuid { get; set; }
        public string ChatGuid { get; set; }
    }

    /// <summary>
    /// Input for bulk updating communication status at the question level (Accept/Reject evidence)
    /// </summary>
    public class UpdateCommunicationStatusInput
    {
        public int InternalAuditPlanChecklistId { get; set; }
        public string QuestionGuid { get; set; }
        public string Status { get; set; } // "Approved" or "Rejected"
    }

    /// <summary>
    /// Input for soft deleting a communication (only sender can delete their own message)
    /// </summary>
    public class SoftDeleteCommunicationInput
    {
        public int InternalAuditPlanChecklistId { get; set; }
        public string QuestionGuid { get; set; }
        public string ChatGuid { get; set; }
    }

    // ============================================
    // Finding Input DTOs
    // ============================================

    /// <summary>
    /// Input for adding a new finding to JSON
    /// </summary>
    public class AddFindingToJsonInput
    {
        public int InternalAuditPlanChecklistId { get; set; }
        public string QuestionGuid { get; set; }

        // Finding data
        public int? Standard { get; set; }
        public string Requirement { get; set; }
        public string Finding { get; set; }
        public string Evidence { get; set; }
        public int? Classification { get; set; }
        public List<IFormFile> Files { get; set; } // Optional file attachments
    }

    /// <summary>
    /// Input for updating an existing finding in JSON
    /// </summary>
    public class UpdateFindingInJsonInput
    {
        public int InternalAuditPlanChecklistId { get; set; }
        public string QuestionGuid { get; set; }
        public string FindingGuid { get; set; }

        // Finding data to update
        public int? Standard { get; set; }
        public string Requirement { get; set; }
        public string Finding { get; set; }
        public string Evidence { get; set; }
        public int? Classification { get; set; }
        public int? StatusId { get; set; }
    }

    /// <summary>
    /// Input for deleting a finding from JSON
    /// </summary>
    public class DeleteFindingFromJsonInput
    {
        public int InternalAuditPlanChecklistId { get; set; }
        public string QuestionGuid { get; set; }
        public string FindingGuid { get; set; }
    }

   
   

    // ============================================
    // Get Findings Input
    // ============================================

    /// <summary>
    /// Input for getting all findings for a question
    /// </summary>
    public class GetFindingsInput
    {
        public int InternalAuditPlanChecklistId { get; set; }
        public string QuestionGuid { get; set; }
    }

    /// <summary>
    /// Output for getting findings
    /// </summary>
    public class GetFindingsOutput
    {
        public List<AuditFindingDataDto> Findings { get; set; }
    }

    // ============================================
    // Get Communications Input
    // ============================================

  


   
    public class StartCommunicationInput
    {
        public int AuditPlanId { get; set; }
        public int ChecklistType { get; set; }  // 1 = Clause, 2 = Process
        public string QuestionGuid { get; set; }
        public string Message { get; set; }
        public long SenderId { get; set; }
        public string SenderName { get; set; }
        public string SenderRole { get; set; }  // "Auditor" or "Auditee"
        public List<CommunicationFileDto> Attachments { get; set; }
    }

    public class StartCommunicationOutput
    {
        public bool Success { get; set; }
        public string NewStatus { get; set; }
        public string CommunicationId { get; set; }
    }
    /// <summary>
    /// Input for getting all communications for a question
    /// </summary>

    public class GetCommunicationsInput
    {
        public int AuditPlanId { get; set; }
        public int ChecklistType { get; set; }
        public string QuestionGuid { get; set; }
        public int InternalAuditPlanChecklistId { get; set; }
    }
    /// <summary>
    /// Output for getting communications
    /// </summary>

    public class GetCommunicationsOutput
    {
        public string QuestionGuid { get; set; }
        public string QuestionText { get; set; }
        public string CurrentStatus { get; set; }
        public List<CommunicationDto> Communications { get; set; }
        public List<StatusHistoryDto> StatusHistory { get; set; }
        public bool IsAuditor { get; set; }
    }

    // ============================================
    // Review File Input/Output
    // ============================================

    /// <summary>
    /// Input for reviewing uploaded files in communication
    /// </summary>
    public class ReviewFileInput
    {
        public int AuditPlanId { get; set; }
        public int ChecklistType { get; set; }
        public string QuestionGuid { get; set; }
        public string FileId { get; set; }
        public string ApprovalStatus { get; set; }  // "Approved" or "Rejected"
        public string ReviewedBy { get; set; }
        public string RejectionReason { get; set; }
    }

    /// <summary>
    /// Output after file review
    /// </summary>
    public class ReviewFileOutput
    {
        public bool Success { get; set; }
        public string NewStatus { get; set; }
        public string Message { get; set; }
    }

    // ============================================
    // Resolve Question Input/Output
    // ============================================

    /// <summary>
    /// Input for resolving a question (marking as Compliant/NonCompliant)
    /// </summary>
    public class ResolveQuestionInput
    {
        public int AuditPlanId { get; set; }
        public int ChecklistType { get; set; }
        public string QuestionGuid { get; set; }
        public string ResolutionType { get; set; }  // "Accept" = ResolvedCompliant, "Reject" = ResolvedNonCompliant
        public string ResolvedBy { get; set; }
        public string Comments { get; set; }
    }

    /// <summary>
    /// Output after question resolution
    /// </summary>
    public class ResolveQuestionOutput
    {
        public bool Success { get; set; }
        public string NewStatus { get; set; }
        public string Message { get; set; }
    }

    // ============================================
    // Communication File Download DTOs
    // ============================================

    /// <summary>
    /// Output for getting a communication file download URL
    /// </summary>
    public class CommunicationFileDownloadOutput
    {
        public string Url { get; set; }
        public string FileName { get; set; }
    }

    /// <summary>
    /// Output for downloading communication file content
    /// </summary>
    public class CommunicationFileContentOutput
    {
        public byte[] FileContent { get; set; }
        public string FileName { get; set; }
        public string ContentType { get; set; }
    }

}
