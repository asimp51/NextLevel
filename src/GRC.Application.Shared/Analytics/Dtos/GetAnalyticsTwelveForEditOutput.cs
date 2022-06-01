using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Analytics.Dtos
{
    public class GetAnalyticsTwelveForEditOutput
    {
		public CreateOrEditAnalyticsTwelveDto AnalyticsTwelve { get; set; }

		public string UserName { get; set;}

		public string OrganizationUnitDisplayName { get; set;}

		public string HSESiteSiteName { get; set;}

		public string AnalyticReportReportName { get; set;}


    }
}