
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.HSE.Master.WasteManagement.Dtos
{
    public class CreateOrEditTblHSEWaterWasteCompositionDto : EntityDto<int?>
    {

		[Required]
		public string WaterWasteCompositionName { get; set; }
		
		

    }
}