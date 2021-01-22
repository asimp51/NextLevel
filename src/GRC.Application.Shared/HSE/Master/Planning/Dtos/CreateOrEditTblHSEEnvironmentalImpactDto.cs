
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.HSE.Master.Planning.Dtos
{
    public class CreateOrEditTblHSEEnvironmentalImpactDto : EntityDto<int?>
    {

		[Required]
		public string EnvironmentalImpactName { get; set; }
		
		

    }
}