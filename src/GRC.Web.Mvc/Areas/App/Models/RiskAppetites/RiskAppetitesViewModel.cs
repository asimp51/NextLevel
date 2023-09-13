using GRC.RiskManagement.Dtos;
using System.Collections.Generic;

namespace GRC.Web.Areas.App.Models.RiskAppetites
{
    public class RiskAppetitesViewModel
    {
        public string FilterText { get; set; }
        public List<RiskTypeDto> RiskTypeList { get; set; }

    }
}