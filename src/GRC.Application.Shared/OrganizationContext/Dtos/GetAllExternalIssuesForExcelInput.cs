using Abp.Application.Services.Dto;
using System;

namespace GRC.OrganizationContext.Dtos
{
    public class GetAllExternalIssuesForExcelInput
    {
		public string Filter { get; set; }

		public int? MaxIssueTypeIdFilter { get; set; }
		public int? MinIssueTypeIdFilter { get; set; }


		 public string IssueCategoryIssueCategoryNameFilter { get; set; }

		 
    }
}