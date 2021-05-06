using GRC.MRM.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.MeetingAttendees
{
    public class CreateOrEditMeetingAttendeeViewModel
    {
       public CreateOrEditMeetingAttendeeDto MeetingAttendee { get; set; }

	   		public string ManagementReviewMeetingLocation { get; set;}

		public string UserName { get; set;}


       public List<MeetingAttendeeManagementReviewLookupTableDto> MeetingAttendeeManagementReviewList { get; set;}

public List<MeetingAttendeeUserLookupTableDto> MeetingAttendeeUserList { get; set;}


	   public bool IsEditMode => MeetingAttendee.Id.HasValue;
    }
}