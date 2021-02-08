
using System;
using Abp.Application.Services.Dto;

namespace GRC.OrganizationContext.Dtos
{
    public class ExternalIssuePositiveImpactDto : EntityDto
    {
		public int ExternalIssueId { get; set; }

		public string PositiveImpact { get; set; }



    }
}