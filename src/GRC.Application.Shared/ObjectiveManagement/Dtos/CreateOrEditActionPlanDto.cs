
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GRC.ObjectiveManagement.Dtos
{
    public class CreateOrEditActionPlanDto : EntityDto<int?>
    {

		public int ObjectiveId { get; set; }
		
		
		public string PlanDescription { get; set; }
		
		
		public DateTime TargetDate { get; set; }
		
		
		public string RequiredResource { get; set; }
		
		
		public string EvaluationMethod { get; set; }

		public List<ActionPlanDto> ActionPlans { get; set; }


	}
}