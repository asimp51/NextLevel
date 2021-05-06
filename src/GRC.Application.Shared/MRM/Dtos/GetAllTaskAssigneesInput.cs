using Abp.Application.Services.Dto;
using System;

namespace GRC.MRM.Dtos
{
    public class GetAllTaskAssigneesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }


		 public string UserNameFilter { get; set; }

		 		 public string AgendaTaskTaskTitleFilter { get; set; }

		 
    }
}