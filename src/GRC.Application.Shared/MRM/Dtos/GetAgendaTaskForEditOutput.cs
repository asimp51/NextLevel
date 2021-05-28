using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.MRM.Dtos
{
    public class GetAgendaTaskForEditOutput
    {
		public CreateOrEditAgendaTaskDto AgendaTask { get; set; }

		public string AgendaMinuteNotes { get; set;}

		public string UserName { get; set;}


    }
}