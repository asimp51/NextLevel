using GRC.LookUps.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.LTAuditTypes
{
    public class CreateOrEditLTAuditTypeViewModel
    {
       public CreateOrEditLTAuditTypeDto LTAuditType { get; set; }

	   
       
	   public bool IsEditMode => LTAuditType.Id.HasValue;
    }
}