
using System;
using Abp.Application.Services.Dto;

namespace GRC.Improvement.Dtos
{
    public class ProjectGoalDto : EntityDto
    {

		 public int? ImprovementProjectId { get; set; }

		 		 public int? GoalId { get; set; }

		 
    }
}