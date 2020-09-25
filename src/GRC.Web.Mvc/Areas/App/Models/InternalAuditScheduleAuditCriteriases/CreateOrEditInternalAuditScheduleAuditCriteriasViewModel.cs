using GRC.InternalAudit.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.InternalAuditScheduleAuditCriteriases
{
    public class CreateOrEditInternalAuditScheduleAuditCriteriasViewModel
    {
       public CreateOrEditInternalAuditScheduleAuditCriteriasDto InternalAuditScheduleAuditCriterias { get; set; }

	   
       
	   public bool IsEditMode => InternalAuditScheduleAuditCriterias.Id.HasValue;
    }
}