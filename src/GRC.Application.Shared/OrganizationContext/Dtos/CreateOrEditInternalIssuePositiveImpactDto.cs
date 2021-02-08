
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.OrganizationContext.Dtos
{
    public class CreateOrEditInternalIssuePositiveImpactDto : EntityDto<int?>
    {

		public int InternalIssueId { get; set; }
		
		
		public string PositiveImpact { get; set; }
		
		

    }
}