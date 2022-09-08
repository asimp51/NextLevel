using Abp.Application.Services.Dto;
using System;

namespace GRC.RiskManagement.Dtos
{
    public class GetAllRiskControlsForExcelInput
    {
		public string Filter { get; set; }

		public string DescriptionFilter { get; set; }

		public string ColorFilter { get; set; }

		public int? MaxControlLimitFilter { get; set; }
		public int? MinControlLimitFilter { get; set; }


		 public string RiskHazardDescriptionFilter { get; set; }

		 
    }
}