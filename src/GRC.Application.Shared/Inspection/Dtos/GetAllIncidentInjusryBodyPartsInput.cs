using Abp.Application.Services.Dto;
using System;

namespace GRC.Inspection.Dtos
{
    public class GetAllIncidentInjusryBodyPartsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }


		 public string IncidentInjuryDescriptionFilter { get; set; }

		 		 public string BodyPartBodyNameFilter { get; set; }

		 
    }
}