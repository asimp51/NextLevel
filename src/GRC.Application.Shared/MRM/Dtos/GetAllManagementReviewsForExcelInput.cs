using Abp.Application.Services.Dto;
using System;

namespace GRC.MRM.Dtos
{
    public class GetAllManagementReviewsForExcelInput
    {
		public string Filter { get; set; }

		public DateTime? MaxStartTimeFilter { get; set; }
		public DateTime? MinStartTimeFilter { get; set; }

		public string MeetingLocationFilter { get; set; }

		public DateTime? MaxEndTimeFilter { get; set; }
		public DateTime? MinEndTimeFilter { get; set; }

		public int IsNotifyFilter { get; set; }

		public int IsCompletedFilter { get; set; }


		 public string LTMeetingTypeMeetingTypeNameFilter { get; set; }

		 		 public string OrganizationUnitDisplayNameFilter { get; set; }

		 		 public string LTMonitoringFrequencyFrequencyNameFilter { get; set; }

		 
    }
}