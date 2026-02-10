using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using GRC.QMS.InternalAudit.Question.Dtos;
using System.Collections.Generic;

namespace GRC.InternalAudit.Dtos
{
    public class GetChecklistQuestionForEditOutput
    {
		public CreateOrEditChecklistQuestionDto ChecklistQuestion { get; set; }
        public CreateOrEditAuditQuestionDto AuditQuestion { get; set; }
        public int CLC { get; set; }

        // Pagination properties
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public bool HasPrevious { get; set; }
        public bool HasNext { get; set; }
        public int PreviousPage { get; set; }
        public int NextPage { get; set; }
        public bool IsAnswered { get; set; }
        public int ProgressPercent { get; set; }  // Changed from decimal to int for frontend display
        public int TotalAnswered { get; set; }
        public int CompletionPercent { get; set; }  // Changed from decimal to int for frontend display

        // JSON-based checklist properties
        public string SubClauseGuid { get; set; }

        // Overall audit progress (for JSON-based checklists)
        public int OverallTotalQuestions { get; set; }
        public int OverallAnsweredQuestions { get; set; }
        public int OverallCompletionPercent { get; set; }

    }
    public class AuditQuestionCountsDto
    {
        public int CLQ { get; set; }
        public int AQ { get; set; }
        public bool IsOverall { get; set; }
    }

    public class SpQuestionResultDto
    {
        // ChecklistQuestion fields
        public int ChecklistQuestionId { get; set; }
        public string Question { get; set; }
        public int ChecklistSubClauseId { get; set; }
        public int InternalAuditPlanChecklistId { get; set; }
        public int OrganizationProcessId { get; set; }
        public int PlanId { get; set; }

        // AuditQuestion fields
        public int AuditQuestionId { get; set; }
        public string Description { get; set; }
        public int? FindingId { get; set; }
        public bool? ReportFinding { get; set; }
        public string FilePath { get; set; }
        public long? CreatorUserId { get; set; }
        public long? LastModifierUserId { get; set; }

        // Pagination properties
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int QuestionNumber { get; set; }
        public int TotalQuestions { get; set; }
        public bool HasPrevious { get; set; }
        public bool HasNext { get; set; }
        public int ProgressPercent { get; set; }  // Changed from decimal to int for frontend display
        public int TotalAnswered { get; set; }
        public int CompletionPercent { get; set; }  // Changed from decimal to int for frontend display
        public bool IsAnswered { get; set; }

        public int CLC { get; set; }
    }

    /// <summary>
    /// DTO for returning compliant, non-compliant, and other finding page numbers
    /// Used for pagination button color-coding
    /// </summary>
    public class AnsweredPagesStatusDto
    {
        /// <summary>
        /// Page numbers where FindingId = 1 (Compliant) - shown in GREEN
        /// </summary>
        public List<int> CompliantPages { get; set; }

        /// <summary>
        /// Page numbers where FindingId = 2 (Non-Compliant) - shown in RED
        /// </summary>
        public List<int> NonCompliantPages { get; set; }

        /// <summary>
        /// Page numbers where FindingId is other values (not 1 or 2) - shown in YELLOW
        /// </summary>
        public List<int> NotApplicablePages { get; set; }
        public List<int> NotAuditedPages { get; set; }

        /// <summary>
        /// Page numbers where the question has communication messages - shown with chat icon
        /// </summary>
        public List<int> CommunicationPages { get; set; }

        public AnsweredPagesStatusDto()
        {
            CompliantPages = new List<int>();
            NonCompliantPages = new List<int>();
            NotApplicablePages = new List<int>();
            NotAuditedPages = new List<int>();
            CommunicationPages = new List<int>();
        }
    }
}
