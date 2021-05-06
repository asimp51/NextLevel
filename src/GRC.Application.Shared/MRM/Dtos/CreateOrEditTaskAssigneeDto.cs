
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.MRM.Dtos
{
    public class CreateOrEditTaskAssigneeDto : EntityDto<int?>
    {

		 public long? AssignedTo { get; set; }
		 
		 		 public int? AgendaTaskId { get; set; }
		 
		 
    }
}