using Abp.Application.Services.Dto;
using System;

namespace GRC.WorkManagement.Dtos
{
    public class GetAllProjectAssigneesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }


		 public string ProjectNameFilter { get; set; }

		 		 public string UserNameFilter { get; set; }

		 
    }
}