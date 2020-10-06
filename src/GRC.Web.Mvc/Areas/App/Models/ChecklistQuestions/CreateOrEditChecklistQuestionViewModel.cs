using GRC.InternalAudit.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.ChecklistQuestions
{
    public class CreateOrEditChecklistQuestionViewModel
    {
       public CreateOrEditChecklistQuestionDto ChecklistQuestion { get; set; }

	   
       
	   public bool IsEditMode => ChecklistQuestion.Id.HasValue;
    }
}