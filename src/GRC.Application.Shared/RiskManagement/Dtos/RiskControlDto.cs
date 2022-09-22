
using System;
using Abp.Application.Services.Dto;

namespace GRC.RiskManagement.Dtos
{
    public class RiskControlDto : EntityDto
    {
		public string Description { get; set; }

		public string Color { get; set; }

		public int? ControlLimit { get; set; }


		 public int? RiskHazardId { get; set; }

		 
    }
    public class HeatMapDto
    {
       public int BaseMatrixScore { get; set; }
       public int count { get; set; }

    }
}