using Abp.Application.Services.Dto;
using System;

namespace GRC.Inspection.Dtos
{
    public class GetAllIncidentCostsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public decimal? MaxWorkerRateFilter { get; set; }
		public decimal? MinWorkerRateFilter { get; set; }

		public decimal? MaxSupervisorRateFilter { get; set; }
		public decimal? MinSupervisorRateFilter { get; set; }

		public decimal? MaxManagerRateFilter { get; set; }
		public decimal? MinManagerRateFilter { get; set; }

		public decimal? MaxExecutiveManagementFilter { get; set; }
		public decimal? MinExecutiveManagementFilter { get; set; }

		public int IsActiveFilter { get; set; }


		 public string Countrycurrency_nameFilter { get; set; }

		 
    }
}