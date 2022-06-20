using Abp.Application.Services.Dto;
using System;

namespace GRC.Analytics.Dtos
{
    public class GetAllAnalyticsTwelveDetailsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public decimal? MaxCountFilter { get; set; }
		public decimal? MinCountFilter { get; set; }

		public string ValueFilter { get; set; }


		 public string AnalyticsTwelveTitleFilter { get; set; }

		 		 public string AnayticsCategoryDisplayNameFilter { get; set; }

		 
    }
}