
using System;
using Abp.Application.Services.Dto;

namespace GRC.MRM.Dtos
{
    public class ManagementReviewDto : EntityDto
    {
		public DateTime MeetingDate { get; set; }

		public string MeetingLocation { get; set; }


		 public int MeetingTypeId { get; set; }

		 		 public long? OrganizationUnitId { get; set; }

		 		 public int MonitoringFrequencyId { get; set; }

		 
    }
}