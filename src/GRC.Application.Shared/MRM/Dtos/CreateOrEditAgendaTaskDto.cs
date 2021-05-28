
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GRC.MRM.Dtos
{
    public class CreateOrEditAgendaTaskDto : EntityDto<int?>
    {

		public string TaskDetail { get; set; }
		
		
		public DateTime TargetDate { get; set; }
		
		
		public int TaskStatus { get; set; }
		
		
		public int TaskPriority { get; set; }
		
		
		public string FilePath { get; set; }
		
		
		public string TaskTitle { get; set; }
		
		
		public int ModuleId { get; set; }
		
		
		public int Progress { get; set; }
		
		
		 public int? AgendaMinuteId { get; set; }
		 
		  public long? AssignedTo { get; set; }

		public List<TodolistDto> Todo { get; set; }


	}
}