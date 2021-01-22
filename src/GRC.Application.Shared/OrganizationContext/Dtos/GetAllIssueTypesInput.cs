using Abp.Application.Services.Dto;
using System;

namespace GRC.OrganizationContext.Dtos
{
    public class GetAllIssueTypesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string IssueTypeNameFilter { get; set; }



    }
}