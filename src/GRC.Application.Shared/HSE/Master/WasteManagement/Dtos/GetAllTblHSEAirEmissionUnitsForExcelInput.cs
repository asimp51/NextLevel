using Abp.Application.Services.Dto;
using System;

namespace GRC.HSE.Master.WasteManagement.Dtos
{
    public class GetAllTblHSEAirEmissionUnitsForExcelInput
    {
		public string Filter { get; set; }

		public string AirEmissionUnitNameFilter { get; set; }



    }
}