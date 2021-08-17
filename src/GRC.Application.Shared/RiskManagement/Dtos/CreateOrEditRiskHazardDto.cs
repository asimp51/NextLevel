
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.RiskManagement.Dtos
{
    public class CreateOrEditRiskHazardDto : EntityDto<int?>
    {

		public string Description { get; set; }
		
		
		public int? IsLegelConcern { get; set; }
		
		
		public string ExistingControls { get; set; }
		
		
		public string BaseRiskRatingName { get; set; }
		
		
		public string BaseRiskRatingColor { get; set; }
		
		
		public int? BaseRiskMatrixToolId { get; set; }
		
		
		public int? IsBaseRiskAcceptable { get; set; }
		
		
		public int? IsContigencyPlan { get; set; }
		
		
		public string FilePath { get; set; }
		
		
		public string ContigencyPlan { get; set; }
		
		
		public string ResidualRiskRatingName { get; set; }
		
		
		public string ResidualRiskRatingColor { get; set; }
		
		
		public int? ResidualRiskMatrixToolId { get; set; }
		
		
		public int? IsResidualRiskAcceptable { get; set; }
		
		
		 public int? RiskImpactId { get; set; }
		 
		 		 public int? RiskTypeId { get; set; }
		 
		 
    }
}