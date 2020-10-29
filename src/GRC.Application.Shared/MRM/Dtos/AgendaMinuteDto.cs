
using System;
using Abp.Application.Services.Dto;

namespace GRC.MRM.Dtos
{
    public class AgendaMinuteDto : EntityDto
    {
		public string Notes { get; set; }

		public int AgendaId { get; set; }



    }
}