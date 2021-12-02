
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.HSE.Dtos
{
    public class CreateOrEditHSESubDto : EntityDto<int?>
    {

		public int? HSEMainId { get; set; }
		
		
		public string Unit { get; set; }
		
		
		 public int? HSECategoryId { get; set; }
		 
		 
    }
}