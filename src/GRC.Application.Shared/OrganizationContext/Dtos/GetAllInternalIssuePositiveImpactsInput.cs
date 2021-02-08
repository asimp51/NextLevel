using Abp.Application.Services.Dto;
using System;

namespace GRC.OrganizationContext.Dtos
{
    public class GetAllInternalIssuePositiveImpactsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public int? MaxInternalIssueIdFilter { get; set; }
		public int? MinInternalIssueIdFilter { get; set; }

		public string PositiveImpactFilter { get; set; }



    }
}