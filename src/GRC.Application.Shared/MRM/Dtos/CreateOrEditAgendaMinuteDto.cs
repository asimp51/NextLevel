
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GRC.MRM.Dtos
{
    public class CreateOrEditAgendaMinuteDto : EntityDto<int?>
    {

		public string Notes { get; set; }
		
		
		public int AgendaId { get; set; }
		
		
		public string FilePath { get; set; }
		
		
		public bool AssignTask { get; set; }
		
		public List<CreateOrEditAgendaTaskDto> agendaActivity { get; set; }


	}
}