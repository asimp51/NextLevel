
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.OrganizationContext.Dtos
{
    public class CreateOrEditContextOfOrganizationDto : EntityDto<int?>
    {

		[Required]
		public string Question { get; set; }
		
		
		[Required]
		public string Answer { get; set; }
		
		

    }
}