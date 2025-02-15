
using System;
using System.Collections.Generic;
using Abp.Application.Services.Dto;
using GRC.Sessions.Dto;

namespace GRC.InternalAudit.Dtos
{
    public class InternalAuditPlanDto : EntityDto
    {
		public int InternalAuditScheduleId { get; set; }

		public DateTime StartDate { get; set; }

		public DateTime EndDate { get; set; }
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
		public int ManDays { get; set; }

		public virtual List<InternalAuditActivityDto> InternalAuditActivities { get; set; }
		public virtual List<InternalAuditPlanAuditorDto> InternalAuditPlanAuditors { get; set; }

		public virtual List<InternalAuditPlanAuditTeamDto> InternalAuditPlanAuditTeams { get; set; }
        

    }
}