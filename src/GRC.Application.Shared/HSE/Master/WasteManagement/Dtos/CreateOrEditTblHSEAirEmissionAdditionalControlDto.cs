
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.HSE.Master.WasteManagement.Dtos
{
    public class CreateOrEditTblHSEAirEmissionAdditionalControlDto : EntityDto<int?>
    {

		[Required]
		public string AirEmissionAdditionalControlName { get; set; }
		
		

    }
}