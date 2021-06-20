
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using GRC.LookUps.Dtos;
using GRC.MRM.Dtos;

namespace GRC.Improvement.Dtos
{
    public class CreateOrEditImprovementProjectDto : EntityDto<int?>
    {

		[Required]
		public string Title { get; set; }
		
		
		public string FilePath { get; set; }
		
		
		public string Description { get; set; }
		
		
		public int? Status { get; set; }
		
		
		public int? Priority { get; set; }
		
		
		public decimal? Budget { get; set; }
		
		
		public DateTime? StartDate { get; set; }
		
		
		public DateTime? EndDate { get; set; }
		
		
		public int? Progress { get; set; }
		
		
		public bool IsApproved { get; set; }
		
		
		public bool IsTeam { get; set; }
		
		
		 public int? TeamId { get; set; }
		 
		 		 public long? ProjectManagerId { get; set; }
		 
		 		 public long? ProjectApproverId { get; set; }
		 
		 		 public long? DepartmentId { get; set; }
		 
		 		 public long? ResponsibilityId { get; set; }
		 
		 		 public int? ProjectTypeId { get; set; }
		 
		 		 public int? ProjectSubTypeId { get; set; }
		public List<int> ProjectGoal { get; set; }

		public List<CreateOrEditProjectResourceDto> ProjectResources { get; set; }
		public List<CreateOrEditProjectBudgetDto> ProjectBudget { get; set; }
		
		public List<int> ProjectDay { get; set; }

		

	}
}