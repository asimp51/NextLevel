using Abp.Application.Services.Dto;
using System;

namespace GRC.HSE.Master.WasteManagement.Dtos
{
    public class GetAllTblHSEWaterWasteCompositionsForExcelInput
    {
		public string Filter { get; set; }

		public string WaterWasteCompositionNameFilter { get; set; }



    }
}