
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.ObjectiveManagement.Dtos
{
    public class CreateOrEditQuarterDto : EntityDto<int?>
    {

		public string Name { get; set; }
		
		

    }
}