using Abp.Application.Services.Dto;
using System;

namespace GRC.OrganizationContext.Dtos
{
    public class GetAllInterestedPartyIssuesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string NeedsFilter { get; set; }

		public string RiskFilter { get; set; }

		public string OpportunityFilter { get; set; }


		 public string InterestedPartyInterestedPartyNameFilter { get; set; }

		 
    }
}