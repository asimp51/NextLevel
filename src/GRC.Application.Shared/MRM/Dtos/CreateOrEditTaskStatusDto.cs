
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.MRM.Dtos
{
    public class CreateOrEditTaskStatusDto : EntityDto<int?>
    {

		public string TaskName { get; set; }
		
		
		public string Color { get; set; }
		
		

    }
}