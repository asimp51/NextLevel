using Abp.Application.Services.Dto;
using System;

namespace GRC.MRM.Dtos
{
    public class GetAllTaskStatusesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string TaskNameFilter { get; set; }

		public string ColorFilter { get; set; }



    }
}