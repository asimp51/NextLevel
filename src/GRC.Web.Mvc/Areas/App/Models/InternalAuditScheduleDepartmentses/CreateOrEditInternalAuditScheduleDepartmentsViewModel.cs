using GRC.InternalAudit.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.InternalAuditScheduleDepartmentses
{
    public class CreateOrEditInternalAuditScheduleDepartmentsViewModel
    {
       public CreateOrEditInternalAuditScheduleDepartmentsDto InternalAuditScheduleDepartments { get; set; }

	   
       
	   public bool IsEditMode => InternalAuditScheduleDepartments.Id.HasValue;
    }
}