using Abp.Application.Services.Dto;
using System;

namespace GRC.FSMS.Master.PRP.Monitoring.Cleaning.Dtos
{
    public class GetAllTblFSItemsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string ItemFilter { get; set; }



    }
}