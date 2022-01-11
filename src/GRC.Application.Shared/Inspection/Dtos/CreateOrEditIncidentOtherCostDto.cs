
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inspection.Dtos
{
    public class CreateOrEditIncidentOtherCostDto : EntityDto<int?>
    {

		public decimal? Cost { get; set; }
		
		
		public string Description { get; set; }
		
		
		 public int? IncidentCostHeadId { get; set; }
		 
		 
    }
}