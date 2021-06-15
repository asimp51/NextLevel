
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Improvement.Dtos
{
    public class CreateOrEditProjectTypeDto : EntityDto<int?>
    {

		public string Name { get; set; }
		
		
		public string Icon { get; set; }
		
		

    }
}