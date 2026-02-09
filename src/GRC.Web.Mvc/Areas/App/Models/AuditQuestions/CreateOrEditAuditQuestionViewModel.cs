using GRC.QMS.InternalAudit.Question.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.AuditQuestions
{
    public class CreateOrEditAuditQuestionViewModel
    {
       public CreateOrEditAuditQuestionDto AuditQuestion { get; set; }
        public string Question { get; set; }
        public int QuestionId { get; set; }
        public int ChecklistSubClauseId { get; set; }
        public int InternalAuditPlanChecklistId { get; set; }

        public int? OrganizationProcessId { get; set; }

        public int CLQ { get; set; }
        public int CLC { get; set; }

        public int AQ { get; set; }

        // Pagination properties
        public int? CurrentPage { get; set; }
        public int? TotalPages { get; set; }
        public bool HasPrevious { get; set; }
        public bool HasNext { get; set; }
        public bool IsAnswered { get; set; }
        public decimal ProgressPercent { get; set; }
        public int TotalAnswered { get; set; }
        public decimal CompletionPercent { get; set; }

        // JSON-based checklist properties
        public string QuestionGuid { get; set; }
        public bool SaveToJson { get; set; }
        public string SubClauseGuid { get; set; }

        // Overall audit progress (for JSON-based checklists)
        public int OverallTotalQuestions { get; set; }
        public int OverallAnsweredQuestions { get; set; }
        public int OverallCompletionPercent { get; set; }

        // Audit Schedule Info
        public string AuditCode { get; set; }

        public bool IsEditMode => AuditQuestion.Id.HasValue;
    }
}