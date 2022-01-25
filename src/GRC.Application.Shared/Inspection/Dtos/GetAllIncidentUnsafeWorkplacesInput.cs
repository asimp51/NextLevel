using Abp.Application.Services.Dto;
using System;

namespace GRC.Inspection.Dtos
{
    public class GetAllIncidentUnsafeWorkplacesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }


		 public string IncidentIncidentNameFilter { get; set; }

		 		 public string IncidentUnsafeConditionNameFilter { get; set; }

		 
    }
}