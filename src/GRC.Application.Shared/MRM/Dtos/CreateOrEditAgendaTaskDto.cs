
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.MRM.Dtos
{
    public class CreateOrEditAgendaTaskDto : EntityDto<int?>
    {

		public int AgendaMinuteId { get; set; }
		
		
		public string TaskDetail { get; set; }
		
		
		public DateTime TargetDate { get; set; }
		
		
		public long AssignedTo { get; set; }
		
		

    }
}