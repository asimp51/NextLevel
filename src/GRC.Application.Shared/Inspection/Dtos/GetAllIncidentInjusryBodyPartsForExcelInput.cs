using Abp.Application.Services.Dto;
using System;

namespace GRC.Inspection.Dtos
{
    public class GetAllIncidentInjusryBodyPartsForExcelInput
    {
		public string Filter { get; set; }


		 public string IncidentInjuryDescriptionFilter { get; set; }

		 		 public string BodyPartBodyNameFilter { get; set; }

		 
    }
}