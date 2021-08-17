using Abp.Application.Services.Dto;
using System;

namespace GRC.RiskManagement.Dtos
{
    public class GetAllRiskActivitiesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string ActivityFilter { get; set; }

		public int? MaxActiviyTypeFilter { get; set; }
		public int? MinActiviyTypeFilter { get; set; }

		public string ImpactFilter { get; set; }


		 public string RiskTitleFilter { get; set; }

		 
    }
}