using Abp.Application.Services.Dto;
using System;

namespace GRC.Inspection.Dtos
{
    public class GetAllIncidentInjuryTreatmentsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }


		 public string IncidentInjuryEmployeeNameFilter { get; set; }

		 		 public string IncidentTreatmentNameFilter { get; set; }

		 
    }
}