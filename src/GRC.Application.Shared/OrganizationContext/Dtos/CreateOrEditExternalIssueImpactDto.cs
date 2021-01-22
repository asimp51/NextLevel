
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.OrganizationContext.Dtos
{
    public class CreateOrEditExternalIssueImpactDto : EntityDto<int?>
    {

		public int ExternalIssueId { get; set; }
		
		
		public string PositiveImpact { get; set; }
		
		
		public string NegativeImpact { get; set; }
		
		

    }
}