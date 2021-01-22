
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.HSE.Master.WasteManagement.Dtos
{
    public class CreateOrEditTblHSEWaterWasteUnitDto : EntityDto<int?>
    {

		[Required]
		public string WaterWasteUnitName { get; set; }
		
		

    }
}