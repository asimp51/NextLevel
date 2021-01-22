using Abp.Application.Services.Dto;
using System;

namespace GRC.OrganizationContext.Dtos
{
    public class GetAllInternalIssuesForExcelInput
    {
		public string Filter { get; set; }

		public int? MaxIssueTypeIdFilter { get; set; }
		public int? MinIssueTypeIdFilter { get; set; }


		 public string IssueCategoryIssueCategoryNameFilter { get; set; }

		 
    }
}