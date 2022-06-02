
using System;
using Abp.Application.Services.Dto;

namespace GRC.Analytics.Dtos
{
    public class AnalyticReportDto : EntityDto
    {
		public string ReportName { get; set; }

		public string StartPeriod { get; set; }

		public DateTime? From { get; set; }

		public DateTime? To { get; set; }


		 public long? UserId { get; set; }

		 		 public long? OrganizationUnitId { get; set; }

		 
    }
}