using Abp.Application.Services.Dto;
using System;

namespace GRC.RiskManagement.Dtos
{
    public class GetAllRiskMitigationsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public int? MaxControlIdFilter { get; set; }
		public int? MinControlIdFilter { get; set; }

		public string DescriptionFilter { get; set; }


		 public string RiskHazardDescriptionFilter { get; set; }

		 
    }
}