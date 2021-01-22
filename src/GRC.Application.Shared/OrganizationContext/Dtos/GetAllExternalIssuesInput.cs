using Abp.Application.Services.Dto;
using System;

namespace GRC.OrganizationContext.Dtos
{
    public class GetAllExternalIssuesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public int? MaxIssueTypeIdFilter { get; set; }
		public int? MinIssueTypeIdFilter { get; set; }


		 public string IssueCategoryIssueCategoryNameFilter { get; set; }

		 
    }
}