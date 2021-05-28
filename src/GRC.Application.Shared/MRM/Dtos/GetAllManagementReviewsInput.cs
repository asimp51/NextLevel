using Abp.Application.Services.Dto;
using System;

namespace GRC.MRM.Dtos
{
    public class GetAllManagementReviewsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public DateTime? MaxStartTimeFilter { get; set; }
		public DateTime? MinStartTimeFilter { get; set; }

		public string MeetingLocationFilter { get; set; }

		public DateTime? MaxEndTimeFilter { get; set; }
		public DateTime? MinEndTimeFilter { get; set; }

		public int IsNotifyFilter { get; set; }

		public int IsCompletedFilter { get; set; }

		public DateTime? MaxNotificationDateFilter { get; set; }
		public DateTime? MinNotificationDateFilter { get; set; }

		public DateTime? MaxCompletedDateFilter { get; set; }
		public DateTime? MinCompletedDateFilter { get; set; }

		public int IsCommunicatedFilter { get; set; }

		public int? MaxProgressFilter { get; set; }
		public int? MinProgressFilter { get; set; }

		public int? MaxStatusFilter { get; set; }
		public int? MinStatusFilter { get; set; }

		public int? MaxReminderTimeFilter { get; set; }
		public int? MinReminderTimeFilter { get; set; }


		 public string LTMeetingTypeMeetingTypeNameFilter { get; set; }

		 		 public string OrganizationUnitDisplayNameFilter { get; set; }

		 		 public string LTMonitoringFrequencyFrequencyNameFilter { get; set; }

		 
    }
}