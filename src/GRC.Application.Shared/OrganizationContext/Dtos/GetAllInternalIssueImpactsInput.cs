using Abp.Application.Services.Dto;
using System;

namespace GRC.OrganizationContext.Dtos
{
    public class GetAllInternalIssueImpactsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public int? MaxInternalIssueIdFilter { get; set; }
		public int? MinInternalIssueIdFilter { get; set; }

		public string PositiveImpactFilter { get; set; }

		public string NegativeImpactFilter { get; set; }



    }
}