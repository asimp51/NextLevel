using GRC.QMS.App.InternalAudit.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.InternalAuditPlanChecklists
{
    public class CreateOrEditInternalAuditPlanChecklistViewModel
    {
       public CreateOrEditInternalAuditPlanChecklistDto InternalAuditPlanChecklist { get; set; }

	   
       
	   public bool IsEditMode => InternalAuditPlanChecklist.Id.HasValue;
    }
}