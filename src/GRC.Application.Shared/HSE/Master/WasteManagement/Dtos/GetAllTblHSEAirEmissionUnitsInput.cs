using Abp.Application.Services.Dto;
using System;

namespace GRC.HSE.Master.WasteManagement.Dtos
{
    public class GetAllTblHSEAirEmissionUnitsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string AirEmissionUnitNameFilter { get; set; }



    }
}