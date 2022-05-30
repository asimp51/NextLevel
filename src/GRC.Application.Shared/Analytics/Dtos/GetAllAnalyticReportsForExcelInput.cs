using Abp.Application.Services.Dto;
using System;

namespace GRC.Analytics.Dtos
{
    public class GetAllAnalyticReportsForExcelInput
    {
		public string Filter { get; set; }

		public string ReportNameFilter { get; set; }



    }
}