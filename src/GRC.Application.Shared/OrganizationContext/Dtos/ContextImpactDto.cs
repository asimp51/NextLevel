
using System;
using Abp.Application.Services.Dto;

namespace GRC.OrganizationContext.Dtos
{
    public class ContextImpactDto : EntityDto
    {
		public int ContextIssueId { get; set; }

		public string PositiveImapct { get; set; }

		public string NegativeImpact { get; set; }



    }
}