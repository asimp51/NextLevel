using Abp.Application.Services.Dto;
using System;

namespace GRC.ObjectiveManagement.Dtos
{
    public class GetAllActionPlansInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public int? MaxObjectiveIdFilter { get; set; }
		public int? MinObjectiveIdFilter { get; set; }

		public string PlanDescriptionFilter { get; set; }

		public DateTime? MaxTargetDateFilter { get; set; }
		public DateTime? MinTargetDateFilter { get; set; }

		public string RequiredResourceFilter { get; set; }

		public string EvaluationMethodFilter { get; set; }



    }
}