using Abp.Application.Services.Dto;
using System;

namespace GRC.OrganizationContext.Dtos
{
    public class GetAllExternalIssueImpactsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public int? MaxExternalIssueIdFilter { get; set; }
		public int? MinExternalIssueIdFilter { get; set; }

		public string PositiveImpactFilter { get; set; }

		public string NegativeImpactFilter { get; set; }



    }
}