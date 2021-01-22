
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.HSE.Master.Operations.Dtos
{
    public class CreateOrEditTblHSEEmergencyControlTypeDto : EntityDto<int?>
    {

		[Required]
		public string EmergencyControlTypeName { get; set; }
		
		

    }
}