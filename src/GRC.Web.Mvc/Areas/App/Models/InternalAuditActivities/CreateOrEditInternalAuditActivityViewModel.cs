using GRC.InternalAudit.Dtos;

using Abp.Extensions;
using GRC.Authorization.Users;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GRC.Web.Areas.App.Models.InternalAuditActivities
{
    public class CreateOrEditInternalAuditActivityViewModel
    {
       public CreateOrEditInternalAuditActivityDto InternalAuditActivity { get; set; }

        public User Auditor { get; set; }

        public IEnumerable<SelectListItem> AuditTeam { get; set; }
        public IEnumerable<SelectListItem> AuditActivityOrganizationUnitList { get; set; }

        public long? MemberedPlanAuditor { get; set; }

        public List<long> MemberedPlanAuditTeam { get; set; }
        public long?[] MemberedOrganizationUnit { get; set; }

        public bool IsEditMode => InternalAuditActivity.Id.HasValue;
    }
}