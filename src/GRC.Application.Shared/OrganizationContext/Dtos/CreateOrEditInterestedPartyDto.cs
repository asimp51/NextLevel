
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.OrganizationContext.Dtos
{
    public class CreateOrEditInterestedPartyDto : EntityDto<int?>
    {

		[Required]
		public string InterestedPartyName { get; set; }
		
		

    }
}