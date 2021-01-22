
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.OrganizationContext.Dtos
{
    public class CreateOrEditIssueCategoryDto : EntityDto<int?>
    {

		public string IssueCategoryName { get; set; }
		
		

    }
}