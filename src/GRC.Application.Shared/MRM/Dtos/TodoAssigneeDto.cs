
using System;
using Abp.Application.Services.Dto;

namespace GRC.MRM.Dtos
{
    public class TodoAssigneeDto : EntityDto
    {

		 public int? TodolistId { get; set; }

		 		 public long? UserId { get; set; }

		 
    }
}