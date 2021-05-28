
using System;
using System.Collections.Generic;
using Abp.Application.Services.Dto;

namespace GRC.MRM.Dtos
{
    public class MeetingAgendaDto : EntityDto
    {
        public virtual string MeetingAgenda  { get; set; }

        public virtual int Progress { get; set; }


        public List<MeetingAgendaDto> Agenda { get; set; }
    }
}