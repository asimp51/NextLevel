using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Improvement.Dtos
{
    public class GetProjectGoalForEditOutput
    {
		public CreateOrEditProjectGoalDto ProjectGoal { get; set; }

		public string ImprovementProjectTitle { get; set;}

		public string GoalName { get; set;}


    }
}