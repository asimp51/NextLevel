
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.HSE.Master.Planning.Dtos
{
    public class CreateOrEditTblHSEHazardSubCategoryDto : EntityDto<int?>
    {

		[Required]
		public string HazardSubCategoryName { get; set; }
		
		
		 public int HazardCategoryId { get; set; }
		 
		 
    }
}