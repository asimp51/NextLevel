
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.OrganizationContext.Dtos
{
    public class CreateOrEditInterestedPartyIssueDto : EntityDto<int?>
    {

		[Required]
		public string Needs { get; set; }
		
		
		public string Risk { get; set; }
		
		
		public string Opportunity { get; set; }
		
		
		 public int? InterestedPartyId { get; set; }
		 
		 
    }
}