using Abp.Application.Services.Dto;
using System;

namespace GRC.Analytics.Dtos
{
    public class GetAllAnalyticReportDetailsForExcelInput
    {
		public string Filter { get; set; }


		 public string AnalyticReportReportNameFilter { get; set; }

		 		 public string AnayticsCategoryDisplayNameFilter { get; set; }

		 
    }
}