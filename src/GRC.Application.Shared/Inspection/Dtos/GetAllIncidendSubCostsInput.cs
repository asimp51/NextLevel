using Abp.Application.Services.Dto;
using System;

namespace GRC.Inspection.Dtos
{
    public class GetAllIncidendSubCostsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public int? MaxWhoFilter { get; set; }
		public int? MinWhoFilter { get; set; }

		public int? MaxHowManyFilter { get; set; }
		public int? MinHowManyFilter { get; set; }

		public int? MaxHowLongFilter { get; set; }
		public int? MinHowLongFilter { get; set; }


		 public string IncidentCostHeadHeadNameFilter { get; set; }

		 
    }
}