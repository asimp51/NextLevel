using Abp.Application.Services.Dto;
using System;

namespace GRC.HSE.Master.WasteManagement.Dtos
{
    public class GetAllTblHSESolidWasteUnitsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string SolidWasteUnitNameFilter { get; set; }



    }
}