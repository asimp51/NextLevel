using Abp.Application.Services.Dto;
using System;

namespace GRC.Inspection.Dtos
{
    public class GetAllIncidentCollaborationsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }


		 public string IncidentIncidentNameFilter { get; set; }

		 		 public string UserNameFilter { get; set; }

		 
    }
}