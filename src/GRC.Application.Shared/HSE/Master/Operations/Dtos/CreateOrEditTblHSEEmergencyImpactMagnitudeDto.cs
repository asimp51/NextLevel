
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.HSE.Master.Operations.Dtos
{
    public class CreateOrEditTblHSEEmergencyImpactMagnitudeDto : EntityDto<int?>
    {

		[Required]
		public string EmergencyImpactMagnitudeName { get; set; }
		
		

    }
}