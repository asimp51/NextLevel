using Abp.Application.Services.Dto;
using System;

namespace GRC.HSE.Master.WasteManagement.Dtos
{
    public class GetAllTblHSEWaterWasteAdditionalControlsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string WaterWasteAdditionalControlNameFilter { get; set; }



    }
}