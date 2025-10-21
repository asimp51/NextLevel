using GRC.DocumentControl.Dtos;
using GRC.RiskManagement.Dtos;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace GRC.Web.Areas.App.Models.Risks
{
    public class RisksViewModel
    {
		public string FilterText { get; set; }
        public List<RiskAssessmentTypeDto> RiskAssessmentTypeList { get; set; }

        public List<RiskDepartmentDto> DepartmentList { get; set; }

        public List<RiskAutoCodeDto> RiskAutoCode { get; set; }
    }
}