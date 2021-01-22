using Abp.Application.Services.Dto;
using System;

namespace GRC.HSE.Master.WasteManagement.Dtos
{
    public class GetAllTblHSEWaterWasteCompositionsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string WaterWasteCompositionNameFilter { get; set; }



    }
}