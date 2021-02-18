using Abp.Application.Services.Dto;
using System;

namespace GRC.MRM.Dtos
{
    public class GetAllManagementReviewsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public DateTime? MaxMeetingDateFilter { get; set; }
		public DateTime? MinMeetingDateFilter { get; set; }

		public string MeetingLocationFilter { get; set; }


		 public string LTMeetingTypeMeetingTypeNameFilter { get; set; }

		 		 public string OrganizationUnitDisplayNameFilter { get; set; }

		 		 public string LTMonitoringFrequencyFrequencyNameFilter { get; set; }

		 
    }
}