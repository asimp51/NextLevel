
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.RiskManagement.Dtos
{
    public class CreateOrEditRiskControlDto : EntityDto<int?>
    {

		public string Description { get; set; }
		
		
		public string Color { get; set; }
		
		
		public int? ControlLimit { get; set; }
		
		
		 public int? RiskHazardId { get; set; }
		 
		 
    }
}