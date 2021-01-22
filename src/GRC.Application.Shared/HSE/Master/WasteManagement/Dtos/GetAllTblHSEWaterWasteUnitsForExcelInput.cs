using Abp.Application.Services.Dto;
using System;

namespace GRC.HSE.Master.WasteManagement.Dtos
{
    public class GetAllTblHSEWaterWasteUnitsForExcelInput
    {
		public string Filter { get; set; }

		public string WaterWasteUnitNameFilter { get; set; }



    }
}