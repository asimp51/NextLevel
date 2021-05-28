
using System;
using Abp.Application.Services.Dto;

namespace GRC.MRM.Dtos
{
    public class TodolistDto : EntityDto
    {
		public string Title { get; set; }

		public string Description { get; set; }

		public DateTime DueDate { get; set; }

		public int TaskId { get; set; }

		public int Progress { get; set; }

		public bool IsCompleted { get; set; }


		 public long? AssignedTo { get; set; }

		 
    }
}