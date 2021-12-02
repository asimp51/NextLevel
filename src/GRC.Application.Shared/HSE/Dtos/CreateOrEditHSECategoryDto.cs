
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.HSE.Dtos
{
    public class CreateOrEditHSECategoryDto : EntityDto<int?>
    {

		public string Name { get; set; }
		
		
		public int? Type { get; set; }
		
		
		public string Unit { get; set; }
		
		

    }
}