
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.MRM.Dtos
{
    public class CreateOrEditTaskDependencyDto : EntityDto<int?>
    {

		public int? Type { get; set; }
		
		
		public int? Offset { get; set; }
		
		
		 public int? TodolistId { get; set; }
		 
		 
    }
}