using System;
using System.Collections.Generic;

namespace GRC.WorkManagement.Dtos
{
    /// <summary>
    /// Complete workflow definition for Custom Workflow (FlowType = 3)
    /// </summary>
    public class WorkflowDefinitionDto
    {
        public int FlowType { get; set; }  // 1=Parallel, 2=Serial, 3=Custom
        public int WorkflowType { get; set; }  // 1=Approval, 2=Acknowledgement, 3=Review, 4=ESign
        public List<WorkflowStageDto> Stages { get; set; }

        public WorkflowDefinitionDto()
        {
            Stages = new List<WorkflowStageDto>();
        }
    }

    /// <summary>
    /// Represents a stage in custom workflow
    /// </summary>
    public class WorkflowStageDto
    {
        public int StageNumber { get; set; }
        public string StageName { get; set; }
        public bool IsParallelStage { get; set; }  // All steps in this stage run in parallel
        public List<WorkflowStepDto> Steps { get; set; }

        public WorkflowStageDto()
        {
            Steps = new List<WorkflowStepDto>();
        }
    }

    /// <summary>
    /// Represents a single step (user) in a workflow stage
    /// </summary>
    public class WorkflowStepDto
    {
        public long UserId { get; set; }
        public string UserName { get; set; }
        public int StepOrder { get; set; }
        public int? Status { get; set; }  // 1=Approved, 2=Rejected, null=Pending
    }

    /// <summary>
    /// DTO for processing custom workflow step actions
    /// </summary>
    public class ProcessCustomWorkflowStepInput
    {
        public int WorkflowId { get; set; }
        public int Status { get; set; }  // 1=Approved, 2=Rejected
        public string Comments { get; set; }
        public byte[] Bytes { get; set; }
        public string FileName { get; set; }
        public string ContentType { get; set; }
        public string FileExtension { get; set; }
    }

    /// <summary>
    /// DTO for acknowledgement action
    /// </summary>
    public class AcknowledgeDocumentInput
    {
        public int WorkflowId { get; set; }
    }

    /// <summary>
    /// DTO for review action
    /// </summary>
    public class ReviewDocumentInput
    {
        public int WorkflowId { get; set; }
        public string Comments { get; set; }
    }

    /// <summary>
    /// DTO for eSign action
    /// </summary>
    public class SignDocumentInput
    {
        public int WorkflowId { get; set; }
        public string SignatureData { get; set; }  // Base64 encoded signature image
    }

    /// <summary>
    /// Wrapper DTO for CreateCustomWorkflow method to avoid multiple complex parameters
    /// </summary>
    public class CreateCustomWorkflowInput
    {
        public int ProjectFileId { get; set; }
        public WorkflowDefinitionDto Definition { get; set; }
    }

    /// <summary>
    /// DTO for resubmitting a rejected document for revision
    /// </summary>
    public class ResubmitRejectedDocumentInput
    {
        public int ProjectFileId { get; set; }
        public string RevisionNotes { get; set; }  // Optional notes about what was revised
    }

    /// <summary>
    /// DTO for workflow summary PDF generation
    /// </summary>
    public class WorkflowSummaryPdfDto
    {
        public int ProjectFileId { get; set; }
        public string DocumentName { get; set; }
        public string DocumentNumber { get; set; }
        public string Version { get; set; }
        public string Status { get; set; }  // Approved, Rejected, Pending
        public int StatusCode { get; set; }  // 1=Pending, 2=Approved, 3=Rejected
        public DateTime? ApprovalDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreationTime { get; set; }
        public string Department { get; set; }
        public string DocumentCategory { get; set; }
        public string DocumentType { get; set; }
        public List<WorkflowParticipantDto> ApprovalWorkflow { get; set; }
        public List<WorkflowParticipantDto> ReviewWorkflow { get; set; }

        public WorkflowSummaryPdfDto()
        {
            ApprovalWorkflow = new List<WorkflowParticipantDto>();
            ReviewWorkflow = new List<WorkflowParticipantDto>();
        }
    }

    /// <summary>
    /// DTO for workflow participant details in PDF
    /// </summary>
    public class WorkflowParticipantDto
    {
        public long UserId { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Status { get; set; }  // APPROVED, DECLINED, CONFIRMED, PENDING
        public int? StatusCode { get; set; }  // 1=Approved, 2=Rejected, null=Pending
        public DateTime? ActionDate { get; set; }
        public string Comment { get; set; }
        public bool HasAttachment { get; set; }
        public string AttachmentName { get; set; }
        public int? StageNumber { get; set; }
        public string StageName { get; set; }
        public int? StepOrder { get; set; }
    }

    /// <summary>
    /// Output DTO for workflow summary PDF download
    /// </summary>
    public class WorkflowSummaryPdfOutput
    {
        public byte[] PdfBytes { get; set; }
        public string FileName { get; set; }
        public string ContentType { get; set; }
    }

    /// <summary>
    /// Input DTO for workflow summary PDF generation
    /// </summary>
    public class GenerateWorkflowPdfInput
    {
        public int ProjectFileId { get; set; }
        /// <summary>
        /// 1 = Summary Only (just workflow details)
        /// 2 = Document with Summary (actual document + workflow summary appended)
        /// </summary>
        public int PdfType { get; set; }
    }

    /// <summary>
    /// DTO for document version history
    /// </summary>
    public class ProjectFileVersionDto
    {
        public int Id { get; set; }
        public int VersionNumber { get; set; }
        public string DocumentName { get; set; }
        public string FileName { get; set; }
        public int? ResolutionStatus { get; set; }  // 1=Pending, 2=Approved, 3=Rejected
        public string Resolution { get; set; }
        public DateTime CreationTime { get; set; }
        public long? CreatorUserId { get; set; }
        public string CreatorUserName { get; set; }
        public int? ParentId { get; set; }
        public bool IsCurrent { get; set; }
    }
}
