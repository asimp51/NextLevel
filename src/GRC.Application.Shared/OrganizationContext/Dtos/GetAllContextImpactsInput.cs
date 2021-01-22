using Abp.Application.Services.Dto;
using System;

namespace GRC.OrganizationContext.Dtos
{
    public class GetAllContextImpactsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public int? MaxContextIssueIdFilter { get; set; }
		public int? MinContextIssueIdFilter { get; set; }

		public string PositiveImapctFilter { get; set; }

		public string NegativeImpactFilter { get; set; }



    }
}