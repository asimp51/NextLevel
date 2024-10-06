using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace GRC.RiskManagement.Dtos
{
    public class GetRiskActivityForViewDto
    {
		public RiskActivityDto RiskActivity { get; set; }
        public List<RiskActivityDto> RiskActivities { get; set; }

        public string RiskTitle { get; set;}

        public List<SelectListItem> ActiviyTypeList { get; private set; } = new List<SelectListItem>
    {
        new SelectListItem { Value = "1", Text = "Routine" },
        new SelectListItem { Value = "2", Text = "Non-Routine" },


    };
    }
}