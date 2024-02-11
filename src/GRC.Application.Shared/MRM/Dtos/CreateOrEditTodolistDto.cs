
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GRC.MRM.Dtos
{
    public class CreateOrEditTodolistDto : EntityDto<int?>
    {

		public string Title { get; set; }

		public int? ParentId { get; set; }

		public string Description { get; set; }
		
		
		public DateTime? DueDate { get; set; }
		
		
		public int TaskId { get; set; }
		
		
		public int Progress { get; set; }
		
		
		public bool IsCompleted { get; set; }
		
		
		 public long? AssignedTo { get; set; }
		public List<long> UserIds { get; set; }


		public int? ModuleId { get; set; }
		public int? MasterRecordId { get; set; }
		public virtual int? Priority { get; set; }


		public int? Status { get; set; }




		public List<dynamic> TodolistUserList { get; set; }

	}
	public class TaskKanban
	{

		public string id { get; set; }
		public string creatorid { get; set; }
		public string title1 { get; set; }
        public string createdon { get; set; }

        public string title { get; set; }
		public string @class { get; set; }

		public string userid { get; set; }

		public string userimage { get; set; }
		public string username { get; set; }

		public string taskpriority { get; set; }
		public string taskpriorityname { get; set; }
		public List<TaskKanban> item { get; set; }


	}

}