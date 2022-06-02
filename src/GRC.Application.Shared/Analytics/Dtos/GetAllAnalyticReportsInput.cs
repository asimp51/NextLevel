using Abp.Application.Services.Dto;
using System;

namespace GRC.Analytics.Dtos
{
    public class GetAllAnalyticReportsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string ReportNameFilter { get; set; }

		public string StartPeriodFilter { get; set; }

		public DateTime? MaxFromFilter { get; set; }
		public DateTime? MinFromFilter { get; set; }

		public DateTime? MaxToFilter { get; set; }
		public DateTime? MinToFilter { get; set; }


		 public string UserNameFilter { get; set; }

		 		 public string OrganizationUnitDisplayNameFilter { get; set; }

		 
    }
}