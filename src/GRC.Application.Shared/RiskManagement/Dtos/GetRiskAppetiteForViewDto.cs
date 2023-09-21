using System.Collections.Generic;

namespace GRC.RiskManagement.Dtos
{
    public class GetRiskAppetiteForViewDto
    {
        public RiskAppetiteDto RiskAppetite { get; set; }

        public string RiskTypeTitle { get; set; }

        public List<RiskAppetiteDto> RiskAppetites { get; set; }


    }
}