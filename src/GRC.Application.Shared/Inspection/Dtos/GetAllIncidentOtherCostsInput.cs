using Abp.Application.Services.Dto;
using System;

namespace GRC.Inspection.Dtos
{
    public class GetAllIncidentOtherCostsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public decimal? MaxCostFilter { get; set; }
		public decimal? MinCostFilter { get; set; }

		public string DescriptionFilter { get; set; }


		 public string IncidentCostHeadHeadNameFilter { get; set; }

		 
    }
}