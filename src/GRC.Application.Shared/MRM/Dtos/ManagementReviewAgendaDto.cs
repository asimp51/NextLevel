
using System;
using Abp.Application.Services.Dto;

namespace GRC.MRM.Dtos
{
    public class ManagementReviewAgendaDto : AuditedEntityDto
    {
		public int ManagementReviewId { get; set; }

		public string MeetingAgenda { get; set; }

		public int? Progress { get; set; }



    }
}