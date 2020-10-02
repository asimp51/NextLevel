using GRC.InternalAudit.Dtos;

using Abp.Extensions;
using GRC.Authorization.Users;
using System.Collections.Generic;

namespace GRC.Web.Areas.App.Models.InternalAuditActivities
{
    public class CreateOrEditInternalAuditActivityViewModel
    {
       public CreateOrEditInternalAuditActivityDto InternalAuditActivity { get; set; }

        public List<User> Auditor { get; set; }

        public List<User> AuditTeam { get; set; }

        public List<long> MemberedPlanAuditor { get; set; }

        public List<long> MemberedPlanAuditTeam { get; set; }

        public bool IsEditMode => InternalAuditActivity.Id.HasValue;
    }
}