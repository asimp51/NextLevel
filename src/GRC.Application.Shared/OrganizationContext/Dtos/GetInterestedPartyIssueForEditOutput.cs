using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GRC.OrganizationContext.Dtos
{
    public class GetInterestedPartyIssueForEditOutput
    {
		public List<CreateOrEditInterestedPartyIssueDto> InterestedPartyIssue { get; set; }

		public string InterestedPartyInterestedPartyName { get; set;}


    }
}