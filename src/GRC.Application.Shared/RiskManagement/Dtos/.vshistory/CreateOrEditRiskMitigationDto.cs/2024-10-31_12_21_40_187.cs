
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.RiskManagement.Dtos
{
    public class CreateOrEditRiskMitigationDto : EntityDto<int?>
    {

		public int? ControlId { get; set; }
        public int? ControlLimit { get; set; }


        public string Description { get; set; }
		
		
		 public int? RiskHazardId { get; set; }
		public bool? TaskAssigned { get; set; }


	}
}