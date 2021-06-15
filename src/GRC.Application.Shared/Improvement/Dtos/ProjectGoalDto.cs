
using System;
using Abp.Application.Services.Dto;

namespace GRC.Improvement.Dtos
{
    public class ProjectGoalDto : EntityDto
    {
		public string Name { get; set; }


		 public int? ImprovementProjectId { get; set; }

		 
    }
}