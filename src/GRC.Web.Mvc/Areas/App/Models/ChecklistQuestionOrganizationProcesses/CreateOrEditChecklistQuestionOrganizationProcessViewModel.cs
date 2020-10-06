using GRC.InternalAudit.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.ChecklistQuestionOrganizationProcesses
{
    public class CreateOrEditChecklistQuestionOrganizationProcessModalViewModel
    {
       public CreateOrEditChecklistQuestionOrganizationProcessDto ChecklistQuestionOrganizationProcess { get; set; }

	   
       
	   public bool IsEditMode => ChecklistQuestionOrganizationProcess.Id.HasValue;
    }
}