
using System;
using System.Collections.Generic;
using Abp.Application.Services.Dto;

namespace GRC.ObjectiveManagement.Dtos
{
    public class ActionPlanDto : EntityDto
    {
		public int ObjectiveId { get; set; }

		public string PlanDescription { get; set; }

		public DateTime TargetDate { get; set; }

		public string RequiredResource { get; set; }

		public string EvaluationMethod { get; set; }

		public List<long> Responsibility { get; set; }


	}
}