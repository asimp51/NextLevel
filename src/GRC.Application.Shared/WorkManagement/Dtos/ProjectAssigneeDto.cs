
using System;
using Abp.Application.Services.Dto;

namespace GRC.WorkManagement.Dtos
{
    public class ProjectAssigneeDto : EntityDto
    {

		 public int? ProjectId { get; set; }

		 		 public long? UserId { get; set; }

		 
    }
}