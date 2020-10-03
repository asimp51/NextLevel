using GRC.InternalAudit.Dtos;

using Abp.Extensions;
using System.Collections.Generic;
using GRC.Authorization.Users;
using Abp.Organizations;
using GRC.LookUps.Dtos;
using GRC.InternalAudit;

namespace GRC.Web.Areas.App.Models.InternalAuditPlans
{
    public class CreateOrEditInternalAuditPlanViewModel
    {
       public CreateOrEditInternalAuditPlanDto InternalAuditPlan { get; set; }
        public List<OrganizationUnit> AllOrganizationUnits { get; set; }
        public CreateOrEditInternalAuditScheduleDto InternalAuditSchedule { get; set; }
        public List<InternalAuditActivityDtoNew> InterAuditPlanActivity { get; set; }

        public List<long> MemberedOrganizationUnits { get; set; }

        public List<LTAuditCriteriaLTAuditTypeLookupTableDto> AuditCriteria { get; set; }

        public List<int> MemberedAuditCriteria { get; set; }
        public List<User> Auditor { get; set; }

        public List<User> AuditTeam { get; set; }

        public List<long> MemberedAuditor { get; set; }

        public List<long> MemberedAuditTeam { get; set; }


        public bool IsEditMode => InternalAuditPlan.Id.HasValue;
    }
}