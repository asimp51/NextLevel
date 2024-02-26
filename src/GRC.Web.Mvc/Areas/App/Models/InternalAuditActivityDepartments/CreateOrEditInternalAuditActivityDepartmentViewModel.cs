using GRC.InternalAudit.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.InternalAuditActivityDepartments
{
    public class CreateOrEditInternalAuditActivityDepartmentModalViewModel
    {
        public CreateOrEditInternalAuditActivityDepartmentDto InternalAuditActivityDepartment { get; set; }

        public string OrganizationUnitDisplayName { get; set; }

        public string InternalAuditActivityDescription { get; set; }

        public List<InternalAuditActivityDepartmentOrganizationUnitLookupTableDto> InternalAuditActivityDepartmentOrganizationUnitList { get; set; }

        public List<InternalAuditActivityDepartmentInternalAuditActivityLookupTableDto> InternalAuditActivityDepartmentInternalAuditActivityList { get; set; }

        public bool IsEditMode => InternalAuditActivityDepartment.Id.HasValue;
    }
}