
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using GRC.LookUps.Dtos;
using GRC.MRM.Dtos;
using GRC.Sessions.Dto;

namespace GRC.Improvement.Dtos
{
    public class CreateOrEditImprovementProjectDto : EntityDto<int?>
    {

		[Required]
		public string Title { get; set; }

		public string ProjectCode { get; set; }

		public string FilePath { get; set; }
		
		
		public string Description { get; set; }
		
		
		public int? Status { get; set; }
		
		
		public int? Priority { get; set; }
		
		
		public decimal? Budget { get; set; }
		
		
		public DateTime? StartDate { get; set; }
		
		
		public DateTime? EndDate { get; set; }
		
		
		public int? Progress { get; set; }
		
		
		public bool IsApproved { get; set; }
		
		
		public int? IsTeam { get; set; }
		
		
		 public int? TeamId { get; set; }
		 
		 		 public long? ProjectManagerId { get; set; }
		

		public long? ProjectApproverId { get; set; }


		public long? DepartmentId { get; set; }

		public string ManagerName { get; set; }
		public string ApproverName { get; set; }
		public string DepartmentName { get; set; }

		public string OrganizationUnitDisplayName { get; set; }

		public string UserName3 { get; set; }

		public string ProjectTypeName { get; set; }

		public string ProjectSubTypeName { get; set; }
		public long? ResponsibilityId { get; set; }
		 
		 		 public int? ProjectTypeId { get; set; }
		 
		 		 public int? ProjectSubTypeId { get; set; }
		public List<int?> ProjectGoal { get; set; }
		public List<string> ProjectGoals { get; set; }
		public List<string> ProjectDays { get; set; }

		public List<CreateOrEditProjectResourceDto> ProjectResources { get; set; }
		public List<CreateOrEditProjectBudgetDto> ProjectBudget { get; set; }
		
		public List<int?> ProjectDay { get; set; }

		public GetCurrentLoginInformationsOutput LoginInformations { get; set; }

		public string GetLogoUrl(string appPath, string logoSkin)
		{
			if (LoginInformations?.Tenant?.LogoId == null)
			{
				return appPath + $"Common/Images/thinkproxlogo.png";
			}

			//id parameter is used to prevent caching only.
			return appPath + "TenantCustomization/GetLogo?tenantId=" + LoginInformations?.Tenant?.Id;
		}

	}
}