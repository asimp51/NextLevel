using Abp.Application.Services.Dto;
using System;

namespace GRC.ObjectiveManagement.Dtos
{
    public class GetAllObjectivesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }
        public int? Type { get; set; }

        public string DescriptionFilter { get; set; }

		public int IsArchieveFilter { get; set; }

		public string ScoreFilter { get; set; }

		public int? MaxObjectivePeriodFilter { get; set; }
		public int? MinObjectivePeriodFilter { get; set; }

		public DateTime? MaxFromDateFilter { get; set; }
		public DateTime? MinFromDateFilter { get; set; }

		public DateTime? MaxToDateFilter { get; set; }
		public DateTime? MinToDateFilter { get; set; }

		public int IsQuarterlyFilter { get; set; }

		public int? MaxProgressFilter { get; set; }
		public int? MinProgressFilter { get; set; }

		public int IsTeamFilter { get; set; }


		 public string ObjectiveLevelLevelNameFilter { get; set; }

		 		 public string OrganizationUnitDisplayNameFilter { get; set; }

		 		 public string UserNameFilter { get; set; }

		 		 public string TblTeamTeamNameFilter { get; set; }

		 		 public string StrategyHubOrganizationUnitFilter { get; set; }
        public int? ObjectiveLevelId { get; set; }

        public int? OrganizationUnitDisplayNameFilter1 { get; set; }

    }
}