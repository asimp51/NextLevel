
using System;
using System.Collections.Generic;
using Abp.Application.Services.Dto;

namespace GRC.MRM.Dtos
{
    public class MeetingAgendaDto : EntityDto
    {
		public string MeetingAgenda { get; set; }


		 public int LTMeetingTypeId { get; set; }

		 public List<MeetingAgendaDto> Agenda { get; set; }
    }
}