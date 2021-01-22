using Abp.Application.Services.Dto;
using System;

namespace GRC.OrganizationContext.Dtos
{
    public class GetAllContextIssuesForExcelInput
    {
		public string Filter { get; set; }


		 public string IssueTypeIssueTypeNameFilter { get; set; }

		 		 public string IssueCategoryIssueCategoryNameFilter { get; set; }

		 
    }
}