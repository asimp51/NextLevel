
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.HSE.Master.WasteManagement.Dtos
{
    public class CreateOrEditTblHSEWaterWasteAdditionalControlDto : EntityDto<int?>
    {

		[Required]
		public string WaterWasteAdditionalControlName { get; set; }
		
		

    }
}