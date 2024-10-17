using GRC.RiskManagement.Dtos;
using GRC.Sessions.Dto;
using System.ComponentModel;
using System.Collections.Generic;
using DevExpress.DataAccess.ObjectBinding;

namespace GRC.Web.Areas.App.Models.Risks
{
   
    public class RiskViewModel : GetRiskForViewDto
    {
        public List<RiskDto> Risks { get; set; }
        public string ToolName { get; set; }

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

    public class RiskMatrixViewModel
    {
        public List<LegendKeyDto> LegendKeyList { get; set; }

        public List<LikelihoodDto> LikelihoodList { get; set; }
        public List<ConsequenceDto> ConsequencesList { get; set; }
        public List<TdData> TdCellData { get; set; }


        public bool IsTool { get; set; }
        public string JsonData { get; set; }


    }

    public class TdData
    {
        public string Id { get; set; }
        public string Value { get; set; }
        public string Color { get; set; }
        public string Title { get; set; }
    }


    public class RiskAppetiteViewModel 
    {
        public List<RiskHazardRiskTypeLookupTableDto> RiskHazardRiskTypeList { get; set; }


    }

}