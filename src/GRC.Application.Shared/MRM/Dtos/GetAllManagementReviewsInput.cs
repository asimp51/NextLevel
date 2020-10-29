using Abp.Application.Services.Dto;
using System;

namespace GRC.MRM.Dtos
{
    public class GetAllManagementReviewsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public int? MaxMeetingTypeFilter { get; set; }
		public int? MinMeetingTypeFilter { get; set; }

		public long? MaxDepartmentFilter { get; set; }
		public long? MinDepartmentFilter { get; set; }

		public DateTime? MaxMeetingDateFilter { get; set; }
		public DateTime? MinMeetingDateFilter { get; set; }

		public string MeetingLocationFilter { get; set; }



    }
}