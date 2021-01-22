
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.OrganizationContext.Dtos
{
    public class CreateOrEditContextImpactDto : EntityDto<int?>
    {

		public int ContextIssueId { get; set; }
		
		
		public string PositiveImapct { get; set; }
		
		
		public string NegativeImpact { get; set; }
		
		

    }
}