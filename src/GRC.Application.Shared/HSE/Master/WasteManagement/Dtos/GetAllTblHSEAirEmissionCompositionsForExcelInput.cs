using Abp.Application.Services.Dto;
using System;

namespace GRC.HSE.Master.WasteManagement.Dtos
{
    public class GetAllTblHSEAirEmissionCompositionsForExcelInput
    {
		public string Filter { get; set; }

		public string AirEmissionCompositionNameFilter { get; set; }



    }
}