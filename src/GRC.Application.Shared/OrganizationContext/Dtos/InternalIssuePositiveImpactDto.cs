
using System;
using Abp.Application.Services.Dto;

namespace GRC.OrganizationContext.Dtos
{
    public class InternalIssuePositiveImpactDto : EntityDto
    {
		public int InternalIssueId { get; set; }

		public string PositiveImpact { get; set; }



    }
}