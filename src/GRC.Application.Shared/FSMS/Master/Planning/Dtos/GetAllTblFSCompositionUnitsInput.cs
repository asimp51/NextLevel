using Abp.Application.Services.Dto;
using System;

namespace GRC.FSMS.Master.Planning.Dtos
{
    public class GetAllTblFSCompositionUnitsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string CompositionUnitNameFilter { get; set; }



    }
}