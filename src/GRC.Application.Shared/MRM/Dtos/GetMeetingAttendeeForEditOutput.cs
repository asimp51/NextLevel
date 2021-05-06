using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.MRM.Dtos
{
    public class GetMeetingAttendeeForEditOutput
    {
		public CreateOrEditMeetingAttendeeDto MeetingAttendee { get; set; }

		public string ManagementReviewMeetingLocation { get; set;}

		public string UserName { get; set;}


    }
}