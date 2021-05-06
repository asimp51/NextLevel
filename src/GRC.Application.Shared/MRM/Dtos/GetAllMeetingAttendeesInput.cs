using Abp.Application.Services.Dto;
using System;

namespace GRC.MRM.Dtos
{
    public class GetAllMeetingAttendeesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }


		 public string ManagementReviewMeetingLocationFilter { get; set; }

		 		 public string UserNameFilter { get; set; }

		 
    }
}