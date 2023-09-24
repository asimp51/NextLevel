using GRC.RiskManagement.Dtos;
using GRC.Sessions.Dto;

namespace GRC.Web.Areas.App.Models.RiskAppetites
{
    public class RiskAppetiteViewModel : GetRiskAppetiteForViewDto
    {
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
    }
}