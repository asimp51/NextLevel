using Abp.Application.Services.Dto;
using System;

namespace GRC.Inspection.Dtos
{
    public class GetAllIncidentUnsafePracticesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }


		 public string IncidentIncidentNameFilter { get; set; }

		 		 public string IncidentUnsafePeopleNameFilter { get; set; }

		 
    }
}