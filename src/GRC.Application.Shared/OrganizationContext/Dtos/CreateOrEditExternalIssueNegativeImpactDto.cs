
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.OrganizationContext.Dtos
{
    public class CreateOrEditExternalIssueNegativeImpactDto : EntityDto<int?>
    {

		public int ExternalIssueId { get; set; }
		
		
		public string NegativeImpact { get; set; }
		
		

    }
}