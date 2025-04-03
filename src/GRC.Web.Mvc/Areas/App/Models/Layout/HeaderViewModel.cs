using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Localization;
using GRC.Dto;
using GRC.RiskManagement.Dtos;
using GRC.Sessions.Dto;

namespace GRC.Web.Areas.App.Models.Layout
{
    public class HeaderViewModel
    {
        public GetCurrentLoginInformationsOutput LoginInformations { get; set; }
        public List<RiskHazardRiskTypeLookupTableDto> SectorList { get; set; }
        public List<GRC.Organizations.Dto.OrganizationUnitDto> OrganizationUnitList { get; set; }
        public OrganizationUnitDto CurrentLogo { get; set; }


        public int SubTenant { get; set; }
        public IReadOnlyList<LanguageInfo> Languages { get; set; }

        public LanguageInfo CurrentLanguage { get; set; }

        public bool IsMultiTenancyEnabled { get; set; }

        public bool IsImpersonatedLogin { get; set; }

        public bool HasUiCustomizationPagePermission { get; set; }

        public int SubscriptionExpireNootifyDayCount { get; set; }

        public string GetShownLoginName()
        {
            var userName = "<span id=\"HeaderCurrentUserName\">" + LoginInformations.User.Name +" " +LoginInformations.User.Surname + "</span>";

            if (!IsMultiTenancyEnabled)
            {
                return userName;
            }

            return LoginInformations.Tenant == null
                ? "<span class='tenancy-name'>.\\</span>" + userName
                : "<span class='tenancy-name'>" + LoginInformations.Tenant.TenancyName + "\\" + "</span>" + userName;
        }

        public string GetLogoUrl(string appPath, string logoSkin)
        {
            if (LoginInformations?.Tenant?.LogoId == null && LoginInformations?.OrganizationUnit.LogoId==null)
            {
                return appPath + $"Common/Images/thinkproxlogo.png";
            }
            else if(LoginInformations?.OrganizationUnit.LogoId!=null)
            {
              return  "data:image/png;base64," + LoginInformations?.OrganizationUnit.Image;
            }

                //id parameter is used to prevent caching only.
                return appPath + "TenantCustomization/GetLogo?tenantId=" + LoginInformations?.Tenant?.Id;
        }

        public string GetProductNameWithEdition()
        {
            const string productName = "Next Level";

            if (LoginInformations.Tenant?.Edition?.DisplayName == null)
            {
                return productName;
            }

            return productName + " " + LoginInformations.Tenant.Edition.DisplayName;
        }
    }
}
