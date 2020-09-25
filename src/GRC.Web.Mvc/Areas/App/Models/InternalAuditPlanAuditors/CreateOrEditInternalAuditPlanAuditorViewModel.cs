using GRC.InternalAudit.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.InternalAuditPlanAuditors
{
    public class CreateOrEditInternalAuditPlanAuditorViewModel
    {
       public CreateOrEditInternalAuditPlanAuditorDto InternalAuditPlanAuditor { get; set; }

	   
       
	   public bool IsEditMode => InternalAuditPlanAuditor.Id.HasValue;
    }
}