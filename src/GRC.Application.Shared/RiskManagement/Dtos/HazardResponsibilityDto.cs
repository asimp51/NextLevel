
using System;
using Abp.Application.Services.Dto;

namespace GRC.RiskManagement.Dtos
{
    public class HazardResponsibilityDto : EntityDto
    {

		 public int? RiskHazardId { get; set; }

		 		 public long? UserId { get; set; }

		 
    }
}