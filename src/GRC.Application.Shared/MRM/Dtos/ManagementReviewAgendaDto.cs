
using System;
using System.Collections.Generic;
using Abp.Application.Services.Dto;

namespace GRC.MRM.Dtos
{
    public class ManagementReviewAgendaDto : AuditedEntityDto
    {
		public int ManagementReviewId { get; set; }

		public string MeetingAgenda { get; set; }

		public int? Progress { get; set; }

        public List<AgendaMinuteDto> AgendaMinutes { get; set; }


    }
}