using GRC.InternalAudit.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.InternalAuditActivityAuditors
{
    public class CreateOrEditInternalAuditActivityAuditorViewModel
    {
       public CreateOrEditInternalAuditActivityAuditorDto InternalAuditActivityAuditor { get; set; }

	   
       
	   public bool IsEditMode => InternalAuditActivityAuditor.Id.HasValue;
    }
}