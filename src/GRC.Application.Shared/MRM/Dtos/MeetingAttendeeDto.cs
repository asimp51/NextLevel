
using System;
using Abp.Application.Services.Dto;

namespace GRC.MRM.Dtos
{
    public class MeetingAttendeeDto : EntityDto
    {

		 public int ManagementReviewId { get; set; }

		 		 public long? UserId { get; set; }

		 
    }
}