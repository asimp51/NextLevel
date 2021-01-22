using Abp.Application.Services.Dto;
using System;

namespace GRC.FSMS.Master.PRP.Monitoring.Dtos
{
    public class GetAllTblPostOperationalChecksInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string ItemNameFilter { get; set; }



    }
}