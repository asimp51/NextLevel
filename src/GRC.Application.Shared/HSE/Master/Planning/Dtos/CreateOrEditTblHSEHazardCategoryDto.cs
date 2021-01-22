
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.HSE.Master.Planning.Dtos
{
    public class CreateOrEditTblHSEHazardCategoryDto : EntityDto<int?>
    {

		[Required]
		public string HazardCategoryName { get; set; }
		
		

    }
}