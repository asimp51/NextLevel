using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace GRC.Inspections.Dtos
{
    /// <summary>
    /// Title level DTO for Inspection Checklists
    /// Equivalent to MastersDto (mainClause) in Internal Audit
    /// </summary>
    public class InspectionTitleDto
    {
        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("id")]
        public int TitleId { get; set; }

        [JsonProperty("guid")]
        public string TitleGuid { get; set; }

        [JsonProperty("subtitles")]
        public List<InspectionSubtitleDto> Subtitles { get; set; }

        public InspectionTitleDto()
        {
            Subtitles = new List<InspectionSubtitleDto>();
        }
    }

    /// <summary>
    /// Subtitle level DTO for Inspection Checklists
    /// Equivalent to ClausesDto (subClause) in Internal Audit
    /// </summary>
    public class InspectionSubtitleDto
    {
        [JsonProperty("subtitle")]
        public string Subtitle { get; set; }

        [JsonProperty("id")]
        public int SubtitleId { get; set; }

        [JsonProperty("guid")]
        public string SubtitleGuid { get; set; }

        [JsonProperty("questions")]
        public List<InspectionQuestionDto> Questions { get; set; }

        public InspectionSubtitleDto()
        {
            Questions = new List<InspectionQuestionDto>();
        }
    }

    /// <summary>
    /// Question level DTO for Inspection Checklists
    /// Supports files and communications like QuesDto in Internal Audit
    /// </summary>
    public class InspectionQuestionDto
    {
        [JsonProperty("question")]
        public string Question { get; set; }

        [JsonProperty("id")]
        public int QuestionId { get; set; }

        [JsonProperty("guid")]
        public string QuestionGuid { get; set; }

        // Inspection Answer Data
        [JsonProperty("findingId", NullValueHandling = NullValueHandling.Ignore)]
        public int? FindingId { get; set; } // 1=Compliant, 2=NonCompliant, 3=NotInspected, 4=NotApplicable

        [JsonProperty("description", NullValueHandling = NullValueHandling.Ignore)]
        public string Description { get; set; } // Inspection notes/comments

        [JsonProperty("reportFinding", NullValueHandling = NullValueHandling.Ignore)]
        public bool ReportFinding { get; set; } // Whether to report as finding

        // Multiple files at question level
        [JsonProperty("files", NullValueHandling = NullValueHandling.Ignore)]
        public List<InspectionFileDto> Files { get; set; }

        // Communication thread at question level
        [JsonProperty("communications", NullValueHandling = NullValueHandling.Ignore)]
        public List<InspectionCommunicationDto> Communications { get; set; }

        // Status Properties
        [JsonProperty("currentStatus")]
        public string CurrentStatus { get; set; } // "NotStarted", "InProgress", "Compliant", "NonCompliant", "Resolved"

        [JsonProperty("statusHistory", NullValueHandling = NullValueHandling.Ignore)]
        public List<InspectionStatusHistoryDto> StatusHistory { get; set; }

        // Resolution
        [JsonProperty("resolvedBy", NullValueHandling = NullValueHandling.Ignore)]
        public string ResolvedBy { get; set; }

        [JsonProperty("resolvedDate", NullValueHandling = NullValueHandling.Ignore)]
        public DateTime? ResolvedDate { get; set; }

        [JsonProperty("resolutionType", NullValueHandling = NullValueHandling.Ignore)]
        public string ResolutionType { get; set; } // "Accepted", "Rejected"

        // Audit Trail Fields
        [JsonProperty("createdBy", NullValueHandling = NullValueHandling.Ignore)]
        public long? CreatedBy { get; set; }

        [JsonProperty("createdByName", NullValueHandling = NullValueHandling.Ignore)]
        public string CreatedByName { get; set; }

        [JsonProperty("createdOn", NullValueHandling = NullValueHandling.Ignore)]
        public DateTime? CreatedOn { get; set; }

        [JsonProperty("lastModifiedBy", NullValueHandling = NullValueHandling.Ignore)]
        public long? LastModifiedBy { get; set; }

        [JsonProperty("lastModifiedByName", NullValueHandling = NullValueHandling.Ignore)]
        public string LastModifiedByName { get; set; }

        [JsonProperty("lastModifiedOn", NullValueHandling = NullValueHandling.Ignore)]
        public DateTime? LastModifiedOn { get; set; }

        public InspectionQuestionDto()
        {
            Communications = new List<InspectionCommunicationDto>();
            Files = new List<InspectionFileDto>();
            StatusHistory = new List<InspectionStatusHistoryDto>();
        }
    }

    /// <summary>
    /// Status history DTO for tracking question status changes
    /// </summary>
    public class InspectionStatusHistoryDto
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

    /// <summary>
    /// File DTO for question-level files in Inspection Checklists
    /// </summary>
    public class InspectionFileDto
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("fileGuid")]
        public string FileGuid { get; set; }

        [JsonProperty("fileName")]
        public string FileName { get; set; }

        [JsonProperty("filePath")]
        public string FilePath { get; set; }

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
    }

    /// <summary>
    /// Communication DTO for question-level discussions in Inspection Checklists
    /// </summary>
    public class InspectionCommunicationDto
    {
        [JsonProperty("chatGuid")]
        public string ChatGuid { get; set; }

        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("senderId")]
        public long? SenderId { get; set; }

        [JsonProperty("senderName")]
        public string SenderName { get; set; }

        [JsonProperty("senderRole")]
        public string SenderRole { get; set; } // "Inspector", "Inspectee"

        [JsonProperty("sentDate")]
        public DateTime SentDate { get; set; }

        [JsonProperty("receiverId")]
        public long? ReceiverId { get; set; }

        [JsonProperty("receiverName")]
        public string ReceiverName { get; set; }

        [JsonProperty("isRead")]
        public bool IsRead { get; set; }

        [JsonProperty("createdDate")]
        public DateTime CreatedDate { get; set; }

        [JsonProperty("isEdited")]
        public bool IsEdited { get; set; }

        [JsonProperty("editedDate")]
        public DateTime? EditedDate { get; set; }

        [JsonProperty("isFileAttached")]
        public bool IsFileAttached { get; set; }

        // Files attached to this communication
        [JsonProperty("files", NullValueHandling = NullValueHandling.Ignore)]
        public List<InspectionFileDto> Files { get; set; }

        public InspectionCommunicationDto()
        {
            Files = new List<InspectionFileDto>();
        }
    }

    /// <summary>
    /// Root DTO containing the complete Inspection Checklist JSON structure
    /// </summary>
    public class InspectionChecklistDataDto
    {
        [JsonProperty("titles")]
        public List<InspectionTitleDto> Titles { get; set; }

        public InspectionChecklistDataDto()
        {
            Titles = new List<InspectionTitleDto>();
        }
    }

    /// <summary>
    /// DTO for creating or editing an Inspection Checklist
    /// </summary>
    public class CreateOrEditInspectionChecklistDto
    {
        public int? Id { get; set; }

        public string ChecklistName { get; set; }

        public string Description { get; set; }

        /// <summary>
        /// JSON data containing the complete checklist structure (titles > subtitles > questions)
        /// </summary>
        public string JsonData { get; set; }
    }

    /// <summary>
    /// Output DTO for viewing an Inspection Checklist
    /// </summary>
    public class GetInspectionChecklistForEditOutput
    {
        public CreateOrEditInspectionChecklistDto InspectionChecklist { get; set; }

        /// <summary>
        /// Parsed JSON data for easy manipulation
        /// </summary>
        public InspectionChecklistDataDto ChecklistData { get; set; }
    }
}
