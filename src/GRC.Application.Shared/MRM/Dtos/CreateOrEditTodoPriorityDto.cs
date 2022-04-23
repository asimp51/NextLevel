
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.MRM.Dtos
{
    public class CreateOrEditTodoPriorityDto : EntityDto<int?>
    {

		public string Name { get; set; }
		
		
		public string Icon { get; set; }
		
		
		public string Color { get; set; }
		
		

    }
}