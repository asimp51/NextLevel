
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

		public int ModuleId { get; set; }
		public int MasterRecordId { get; set; }
		public virtual int? Priority { get; set; }


		public int? Status { get; set; }




		public List<TodolistUserLookupTableDto> TodolistUserList { get; set; }

	}
	public class TaskKanban
	{

		public string id { get; set; }

		public string title { get; set; }
		public string @class { get; set; }

		public string UserId { get; set; }

		public string UserImage { get; set; }
		public string UserName { get; set; }

		public string TaskPriority { get; set; }
		public string TaskPriorityName { get; set; }
		public List<TaskKanban> item { get; set; }


	}

}