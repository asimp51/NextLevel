using Abp.Application.Services.Dto;
using System;

namespace GRC.Analytics.Dtos
{
    public class GetAllAnalyticsTwelvesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }
        public int Id { get; set; }


        public string TitleFilter { get; set; }

		public string DescriptionFilter { get; set; }

		public DateTime? MaxStartDateFilter { get; set; }
		public DateTime? MinStartDateFilter { get; set; }

		public DateTime? MaxEndDateFilter { get; set; }
		public DateTime? MinEndDateFilter { get; set; }

		public string PeriodFilter { get; set; }


		 public string UserNameFilter { get; set; }

		 		 public string OrganizationUnitDisplayNameFilter { get; set; }

		 		 public string HSESiteSiteNameFilter { get; set; }

		 		 public string AnalyticReportReportNameFilter { get; set; }

		 
    }
}