
using System;
using Abp.Application.Services.Dto;

namespace GRC.OrganizationContext.Dtos
{
    public class InterestedPartyIssueDto : EntityDto
    {
		public string Needs { get; set; }

		public string Risk { get; set; }

		public string Opportunity { get; set; }


		 public int? InterestedPartyId { get; set; }

		 
    }
}