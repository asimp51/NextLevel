
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.HSE.Master.Operations.Dtos
{
    public class CreateOrEditTblHSEEmergencyTypeDto : EntityDto<int?>
    {

		[Required]
		public string EmergencyTypeName { get; set; }
		
		

    }
}