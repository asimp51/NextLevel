
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.RiskManagement.Dtos
{
    public class CreateOrEditRiskImpactDto : EntityDto<int?>
    {

		public string Title { get; set; }
		
		
		public string Description { get; set; }
		
		

    }
}