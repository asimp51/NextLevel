using Abp.Application.Services.Dto;
using System;

namespace GRC.Analytics.Dtos
{
    public class GetAllAnalyticReportsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string ReportNameFilter { get; set; }



    }
}