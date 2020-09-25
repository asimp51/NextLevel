using GRC.InternalAudit.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.InternalAuditActivities
{
    public class CreateOrEditInternalAuditActivityViewModel
    {
       public CreateOrEditInternalAuditActivityDto InternalAuditActivity { get; set; }

	   
       
	   public bool IsEditMode => InternalAuditActivity.Id.HasValue;
    }
}