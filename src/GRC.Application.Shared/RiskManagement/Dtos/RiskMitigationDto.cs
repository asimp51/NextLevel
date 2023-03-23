
using System;
using Abp.Application.Services.Dto;

namespace GRC.RiskManagement.Dtos
{
    public class RiskMitigationDto : EntityDto
    {
		public int? ControlId { get; set; }

		public string Description { get; set; }

        public int? ControlLimit { get; set; }

        public int? RiskHazardId { get; set; }

		 
    }
}