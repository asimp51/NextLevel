
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.HSE.Master.Operations.Dtos
{
    public class CreateOrEditTblHSEEmergencyProbableOccurrenceDto : EntityDto<int?>
    {

		[Required]
		public string EmergencyProbableOccurrenceName { get; set; }
		
		

    }
}