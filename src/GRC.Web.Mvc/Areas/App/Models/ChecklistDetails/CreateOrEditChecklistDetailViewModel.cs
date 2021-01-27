using GRC.QMS.App.InternalAudit.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.ChecklistDetails
{
    public class CreateOrEditChecklistDetailViewModel
    {
       public CreateOrEditChecklistDetailDto ChecklistDetail { get; set; }

	   
       
	   public bool IsEditMode => ChecklistDetail.Id.HasValue;
    }
}