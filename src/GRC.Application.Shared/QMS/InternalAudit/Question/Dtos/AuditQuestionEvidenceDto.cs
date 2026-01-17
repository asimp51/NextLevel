using System;
using System.Collections.Generic;

namespace GRC.QMS.InternalAudit.Question.Dtos
{
    /// <summary>
    /// DTO for audit question evidence file
    /// </summary>
    public class AuditQuestionEvidenceDto
    {
        public string FileId { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public string FileExtension { get; set; }
        public long? FileSize { get; set; }
        public DateTime? UploadedOn { get; set; }
        public string UploadedBy { get; set; }
        public DateTime UploadedDate { get; set; }
    }

    /// <summary>
    /// Input for uploading multiple evidence files
    /// </summary>
    public class UploadMultipleEvidenceFilesInput
    {
        public int? AuditQuestionId { get; set; }
        public string QuestionGuid { get; set; }
        public int? InternalAuditPlanChecklistId { get; set; }
        public bool IsJsonBased { get; set; }
    }

    /// <summary>
    /// Input for getting evidence files
    /// </summary>
    public class GetEvidenceFilesInput
    {
        public int? AuditQuestionId { get; set; }
        public string QuestionGuid { get; set; }
        public int? InternalAuditPlanChecklistId { get; set; }
        public bool IsJsonBased { get; set; }
    }

    /// <summary>
    /// Input for deleting evidence file
    /// </summary>
    public class DeleteEvidenceFileInput
    {
        public int? AuditQuestionId { get; set; }
        public string QuestionGuid { get; set; }
        public int? InternalAuditPlanChecklistId { get; set; }
        public bool IsJsonBased { get; set; }
        public string FilePath { get; set; }
    }

    /// <summary>
    /// Output for evidence files list
    /// </summary>
    public class GetEvidenceFilesOutput
    {
        public List<AuditQuestionEvidenceDto> Files { get; set; }

        public GetEvidenceFilesOutput()
        {
            Files = new List<AuditQuestionEvidenceDto>();
        }
    }
}
