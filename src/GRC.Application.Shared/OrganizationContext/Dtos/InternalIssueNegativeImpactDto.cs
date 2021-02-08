
using System;
using Abp.Application.Services.Dto;

namespace GRC.OrganizationContext.Dtos
{
    public class InternalIssueNegativeImpactDto : EntityDto
    {
		public int InternalIssueId { get; set; }

		public string NegativeImpact { get; set; }



    }
}