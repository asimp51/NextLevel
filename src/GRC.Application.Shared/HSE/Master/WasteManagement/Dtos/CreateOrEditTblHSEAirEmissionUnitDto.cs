
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.HSE.Master.WasteManagement.Dtos
{
    public class CreateOrEditTblHSEAirEmissionUnitDto : EntityDto<int?>
    {

		[Required]
		public string AirEmissionUnitName { get; set; }
		
		

    }
}