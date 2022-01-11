
using System;
using Abp.Application.Services.Dto;

namespace GRC.Inspection.Dtos
{
    public class IncidentOtherCostDto : EntityDto
    {
		public decimal? Cost { get; set; }

		public string Description { get; set; }


		 public int? IncidentCostHeadId { get; set; }

		 
    }
}