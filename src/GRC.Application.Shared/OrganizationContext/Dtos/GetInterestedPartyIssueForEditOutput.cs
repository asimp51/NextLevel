using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.OrganizationContext.Dtos
{
    public class GetInterestedPartyIssueForEditOutput
    {
		public CreateOrEditInterestedPartyIssueDto InterestedPartyIssue { get; set; }

		public string InterestedPartyInterestedPartyName { get; set;}


    }
}