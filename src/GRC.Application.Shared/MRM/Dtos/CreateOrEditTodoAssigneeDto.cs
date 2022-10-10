
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.MRM.Dtos
{
    public class CreateOrEditTodoAssigneeDto : EntityDto<int?>
    {

		 public int? TodolistId { get; set; }
		 
		 		 public long? UserId { get; set; }
		 
		 
    }
}