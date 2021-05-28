using Abp.Application.Services.Dto;
using System;

namespace GRC.ObjectiveManagement.Dtos
{
    public class GetAllKeyResultsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string TitleFilter { get; set; }

		public int? MaxStatusFilter { get; set; }
		public int? MinStatusFilter { get; set; }

		public string ScoreFilter { get; set; }

		public DateTime? MaxDueDateFilter { get; set; }
		public DateTime? MinDueDateFilter { get; set; }

		public int? MaxResultTypeFilter { get; set; }
		public int? MinResultTypeFilter { get; set; }

		public string ResultTypeNameFilter { get; set; }

		public string StartValueFilter { get; set; }

		public string TargetValueFilter { get; set; }

		public int? MaxProgressFilter { get; set; }
		public int? MinProgressFilter { get; set; }


		 public string ObjectiveDescriptionFilter { get; set; }

		 		 public string UserNameFilter { get; set; }

		 
    }
}