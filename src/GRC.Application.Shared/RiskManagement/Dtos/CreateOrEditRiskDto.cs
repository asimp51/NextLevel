
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.RiskManagement.Dtos
{
    public class CreateOrEditRiskDto : EntityDto<int?>
    {

		public string Title { get; set; }
		
		
		public string Description { get; set; }
		
		
		public int? RiskType { get; set; }
		
		
		public int? RiskScope { get; set; }
		
		
		public DateTime? DueDate { get; set; }
		
		
		 public long? OrganizationUnitId { get; set; }
		 
		 
    }
}