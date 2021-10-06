
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.MRM.Dtos
{
    public class CreateOrEditTaskPriorityDto : EntityDto<int?>
    {

		public string PriorityName { get; set; }
		
		
		public string Color { get; set; }
		
		

    }
}