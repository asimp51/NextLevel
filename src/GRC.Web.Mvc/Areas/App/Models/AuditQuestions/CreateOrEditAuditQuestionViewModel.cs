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

        public int? OrganizationProessId { get; set; }

        public int CLQ { get; set; }
        public int CLC { get; set; }

        public int AQ { get; set; }


        public bool IsEditMode => AuditQuestion.Id.HasValue;
    }
}