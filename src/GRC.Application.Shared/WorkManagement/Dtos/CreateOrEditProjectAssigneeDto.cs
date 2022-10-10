
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.WorkManagement.Dtos
{
    public class CreateOrEditProjectAssigneeDto : EntityDto<int?>
    {

		 public int? ProjectId { get; set; }
		 
		 		 public long? UserId { get; set; }
		 
		 
    }
}