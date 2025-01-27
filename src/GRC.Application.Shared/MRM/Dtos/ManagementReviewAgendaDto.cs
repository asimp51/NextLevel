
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

        public string Notes { get; set; }


        public int AgendaId { get; set; }


        public string FilePath { get; set; }


        public bool AssignTask { get; set; }

    }
}