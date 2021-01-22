using Abp.Application.Services.Dto;
using System;

namespace GRC.FSMS.Master.Recal.Dtos
{
    public class GetAllTblFSUnitsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string UnitFilter { get; set; }



    }
}