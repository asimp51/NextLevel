using GRC.RiskManagement.Dtos;
using System.Collections.Generic;

namespace GRC.Web.Areas.App.Models.Risks
{
    public class RiskViewModel : GetRiskForViewDto
    {
        public List<RiskDto> Risks { get; set; }

    }

    public class RiskMatrixViewModel
    {
        public List<LegendKeyDto> LegendKeyList { get; set; }

        public List<LikelihoodDto> LikelihoodList { get; set; }
        public List<ConsequenceDto> ConsequencesList { get; set; }
        public bool IsTool { get; set; }

    }
}