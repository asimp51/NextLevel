using Abp.Application.Services.Dto;
using System;

namespace GRC.OrganizationContext.Dtos
{
    public class GetAllInternalIssueNegativeImpactsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public int? MaxInternalIssueIdFilter { get; set; }
		public int? MinInternalIssueIdFilter { get; set; }

		public string NegativeImpactFilter { get; set; }



    }
}