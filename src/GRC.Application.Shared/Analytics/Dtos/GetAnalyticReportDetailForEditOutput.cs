using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Analytics.Dtos
{
    public class GetAnalyticReportDetailForEditOutput
    {
		public CreateOrEditAnalyticReportDetailDto AnalyticReportDetail { get; set; }

		public string AnalyticReportReportName { get; set;}

		public string AnayticsCategoryDisplayName { get; set;}


    }
}