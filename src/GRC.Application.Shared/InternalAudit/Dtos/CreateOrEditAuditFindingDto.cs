
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GRC.InternalAudit.Dtos
{
    public class CreateOrEditAuditFindingDto : EntityDto<int?>
    {
        public string FindingGuid { get; set; } // Unique ID for the finding

        public int? Standard { get; set; }

        public virtual string NCStatement { get; set; }

        public string Requirement { get; set; }
		
		
		public string Finding { get; set; }
		
		
		public string Evidence { get; set; }
		
		
		public string FilePath { get; set; }
		
		
		public int? Classification { get; set; }
		
		
		public int? InternalAuditPlanId { get; set; }
        public int? InternalAuditChecklistId { get; set; }


        public int? ChecklistQuestionId { get; set; }
		 
		 		 public int? OrganizationProcessId { get; set; }
		 
		 		 public long? OrganizationUnitId { get; set; }

		public int? isReportRefresh { get; set; }


		public List<SelectListItem> ClassificationList { get; private set; } = new List<SelectListItem>
	{
		new SelectListItem { Value = "1", Text = "Major NC" },
		new SelectListItem { Value = "2", Text = "Minor NC" },
	//	new SelectListItem { Value = "3", Text = "Observation" },
		new SelectListItem { Value = "4", Text = "To be determined later" },


	};


	}
}