
using System;
using Abp.Application.Services.Dto;

namespace GRC.MRM.Dtos
{
    public class TaskDependencyDto : EntityDto
    {
		public int? Type { get; set; }

		public int? Offset { get; set; }


		 public int? TodolistId { get; set; }

		 
    }
}