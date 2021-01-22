
using System;
using Abp.Application.Services.Dto;

namespace GRC.OrganizationContext.Dtos
{
    public class ExternalIssueImpactDto : EntityDto
    {
		public int ExternalIssueId { get; set; }

		public string PositiveImpact { get; set; }

		public string NegativeImpact { get; set; }



    }
}