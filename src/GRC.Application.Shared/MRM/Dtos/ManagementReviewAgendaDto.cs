
using System;
using Abp.Application.Services.Dto;

namespace GRC.MRM.Dtos
{
    public class ManagementReviewAgendaDto : EntityDto
    {
		public int ManagementReviewId { get; set; }

		public string Agenda { get; set; }

		public int Progress { get; set; }



    }
}