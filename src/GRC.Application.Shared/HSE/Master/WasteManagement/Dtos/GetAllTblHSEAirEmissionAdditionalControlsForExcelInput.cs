using Abp.Application.Services.Dto;
using System;

namespace GRC.HSE.Master.WasteManagement.Dtos
{
    public class GetAllTblHSEAirEmissionAdditionalControlsForExcelInput
    {
		public string Filter { get; set; }

		public string AirEmissionAdditionalControlNameFilter { get; set; }



    }
}