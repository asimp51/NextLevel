
using System;
using Abp.Application.Services.Dto;

namespace GRC.MRM.Dtos
{
    public class TaskAssigneeDto : EntityDto
    {

		 public long? AssignedTo { get; set; }

		 		 public int? AgendaTaskId { get; set; }

		 
    }
}