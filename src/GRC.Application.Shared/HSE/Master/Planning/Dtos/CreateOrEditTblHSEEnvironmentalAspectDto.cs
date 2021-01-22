
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.HSE.Master.Planning.Dtos
{
    public class CreateOrEditTblHSEEnvironmentalAspectDto : EntityDto<int?>
    {

		[Required]
		public string EnvironmentalAspectName { get; set; }
		
		

    }
}