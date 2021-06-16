
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GRC.MRM.Dtos
{
    public class CreateOrEditTodolistDto : EntityDto<int?>
    {

		[Required]
		public string Title { get; set; }
		
		
		public string Description { get; set; }
		
		
		public DateTime DueDate { get; set; }
		
		
		public int TaskId { get; set; }
		
		
		public int Progress { get; set; }
		
		
		public bool IsCompleted { get; set; }
		
		
		 public long? AssignedTo { get; set; }

		public List<TodolistUserLookupTableDto> TodolistUserList { get; set; }

	}
}