using Abp.Application.Services.Dto;
using System;

namespace GRC.HSE.Dtos
{
    public class GetAllHSEMainsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public DateTime? MaxReportingPeriodFilter { get; set; }
		public DateTime? MinReportingPeriodFilter { get; set; }


		 public string HSESiteSiteNameFilter { get; set; }

		 
    }
}