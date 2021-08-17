
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.RiskManagement.Dtos
{
    public class CreateOrEditHazardResponsibilityDto : EntityDto<int?>
    {

		 public int? RiskHazardId { get; set; }
		 
		 		 public long? UserId { get; set; }
		 
		 
    }
}