
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.RiskManagement.Dtos
{
    public class CreateOrEditRiskActivityDto : EntityDto<int?>
    {

		public string Activity { get; set; }
		
		
		public int? ActiviyType { get; set; }
		
		
		public string Impact { get; set; }
		
		
		 public int? RiskId { get; set; }
		 
		 
    }
}