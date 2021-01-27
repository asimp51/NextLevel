using GRC.InternalAudit.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.ChecklistMasters
{
    public class CreateOrEditChecklistMasterViewModel
    {
       public CreateOrEditChecklistMasterDto ChecklistMaster { get; set; }

	   
       
	   public bool IsEditMode => ChecklistMaster.Id.HasValue;
    }
}