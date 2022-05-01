
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inspection.Dtos
{
    public class CreateOrEditIncidentCostDto : EntityDto<int?>
    {

		public decimal? WorkerRate { get; set; }
		
		
		public decimal? SupervisorRate { get; set; }
		
		
		public decimal? ManagerRate { get; set; }
		
		
		public decimal? ExecutiveManagement { get; set; }
		
		
		public bool IsActive { get; set; }
		
		
		 public int? CountryId { get; set; }
		 
		 
    }
}