using GRC.InternalAudit.Dtos;

using Abp.Extensions;
using System.Collections.Generic;
using GRC.Authorization.Users;
using Abp.Organizations;
using GRC.LookUps.Dtos;
using GRC.InternalAudit;
using GRC.Sessions.Dto;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GRC.Web.Areas.App.Models.InternalAuditPlans
{
    public class CreateOrEditInternalAuditPlanViewModel
    {
       public CreateOrEditInternalAuditPlanDto InternalAuditPlan { get; set; }
        public CreateOrEditInternalAuditScheduleDto InternalAuditSchedule { get; set; }
        public List<InternalAuditActivityDto> InterAuditPlanActivity { get; set; }

        public string MemberedCompanies { get; set; }

        public string MemberedOrganizationUnits { get; set; }

        public string MemberedAuditCriteria { get; set; }
        public IEnumerable<SelectListItem> Auditor { get; set; }

        public List<User> AuditTeam { get; set; }

        public long? MemberedAuditor { get; set; }

        public List<long> MemberedAuditTeam { get; set; }

        public GetCurrentLoginInformationsOutput LoginInformations { get; set; }

        public string GetLogoUrl(string appPath, string logoSkin)
        {
            if (LoginInformations?.Tenant?.LogoId == null)
            {
                return appPath + $"Common/Images/thinkproxlogo.png";
            }

            //id parameter is used to prevent caching only.
            return appPath + "TenantCustomization/GetLogo?tenantId=" + LoginInformations?.Tenant?.Id;
        }
        public bool IsEditMode => InternalAuditPlan.Id.HasValue;
    }
}