using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.MRM.Dtos
{
    public class GetMeetingAgendaForEditOutput
    {
		public CreateOrEditMeetingAgendaDto MeetingAgenda { get; set; }

		public string LTMeetingTypeMeetingTypeName { get; set;}


    }
}