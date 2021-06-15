using Abp.Application.Services.Dto;
using System;

namespace GRC.Improvement.Dtos
{
    public class GetAllImprovementProjectsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string TitleFilter { get; set; }

		public string FilePathFilter { get; set; }

		public string DescriptionFilter { get; set; }

		public int? MaxStatusFilter { get; set; }
		public int? MinStatusFilter { get; set; }

		public int? MaxPriorityFilter { get; set; }
		public int? MinPriorityFilter { get; set; }

		public decimal? MaxBudgetFilter { get; set; }
		public decimal? MinBudgetFilter { get; set; }

		public DateTime? MaxStartDateFilter { get; set; }
		public DateTime? MinStartDateFilter { get; set; }

		public DateTime? MaxEndDateFilter { get; set; }
		public DateTime? MinEndDateFilter { get; set; }

		public int? MaxProgressFilter { get; set; }
		public int? MinProgressFilter { get; set; }

		public int IsApprovedFilter { get; set; }

		public int IsTeamFilter { get; set; }


		 public string TblTeamTeamNameFilter { get; set; }

		 		 public string UserNameFilter { get; set; }

		 		 public string UserName2Filter { get; set; }

		 		 public string OrganizationUnitDisplayNameFilter { get; set; }

		 		 public string UserName3Filter { get; set; }

		 		 public string ProjectTypeNameFilter { get; set; }

		 		 public string ProjectSubTypeNameFilter { get; set; }

		 
    }
}