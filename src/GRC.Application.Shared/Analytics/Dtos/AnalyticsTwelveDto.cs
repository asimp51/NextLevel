
using System;
using Abp.Application.Services.Dto;

namespace GRC.Analytics.Dtos
{
    public class AnalyticsTwelveDto : EntityDto
    {
		public string Title { get; set; }

		public string Description { get; set; }

		public DateTime? StartDate { get; set; }

		public DateTime EndDate { get; set; }

		public string Period { get; set; }


		 public long? UserId { get; set; }

		 		 public long? OrganizationUnitId { get; set; }

		 		 public int? HSESiteId { get; set; }

		 		 public int? AnalyticReportId { get; set; }

		 
    }
}