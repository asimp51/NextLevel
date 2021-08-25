using Abp.Application.Services.Dto;
using System;

namespace GRC.RiskManagement.Dtos
{
    public class GetAllRiskHazardsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string DescriptionFilter { get; set; }

		public int? MaxIsLegelConcernFilter { get; set; }
		public int? MinIsLegelConcernFilter { get; set; }

		public string ExistingControlsFilter { get; set; }

		public string BaseRiskRatingNameFilter { get; set; }

		public string BaseRiskRatingColorFilter { get; set; }

		public int? MaxBaseRiskMatrixToolIdFilter { get; set; }
		public int? MinBaseRiskMatrixToolIdFilter { get; set; }

		public int? MaxIsBaseRiskAcceptableFilter { get; set; }
		public int? MinIsBaseRiskAcceptableFilter { get; set; }

		public int? MaxIsContigencyPlanFilter { get; set; }
		public int? MinIsContigencyPlanFilter { get; set; }

		public string FilePathFilter { get; set; }

		public string ContigencyPlanFilter { get; set; }

		public string ResidualRiskRatingNameFilter { get; set; }

		public string ResidualRiskRatingColorFilter { get; set; }

		public int? MaxResidualRiskMatrixToolIdFilter { get; set; }
		public int? MinResidualRiskMatrixToolIdFilter { get; set; }

		public int? MaxIsResidualRiskAcceptableFilter { get; set; }
		public int? MinIsResidualRiskAcceptableFilter { get; set; }


		 public string RiskImpactTitleFilter { get; set; }

		 		 public string RiskTypeTitleFilter { get; set; }

		 		 public string RiskActivityActivityFilter { get; set; }

		 
    }
}