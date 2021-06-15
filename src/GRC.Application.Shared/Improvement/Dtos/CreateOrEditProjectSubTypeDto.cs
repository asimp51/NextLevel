
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Improvement.Dtos
{
    public class CreateOrEditProjectSubTypeDto : EntityDto<int?>
    {

		public string Name { get; set; }
		
		
		 public int? ProjectTypeId { get; set; }
		 
		 
    }
}