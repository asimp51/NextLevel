using Abp.Application.Services.Dto;
using System;

namespace GRC.LookUps.Dtos
{
    public class GetAllLTProcessesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public long? MaxDeparmentIdFilter { get; set; }
		public long? MinDeparmentIdFilter { get; set; }

		public string ProcessNameFilter { get; set; }



    }
}