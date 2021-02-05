
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.ObjectiveManagement.Dtos
{
    public class CreateOrEditObjectiveResponsibilityDto : EntityDto<int?>
    {

		 public int ObjectiveId { get; set; }
		 
		 		 public long UserId { get; set; }
		 
		 
    }
}