using Abp.Application.Services.Dto;
using System;

namespace GRC.Inspection.Dtos
{
    public class GetAllIncidentinjuryNaturesForExcelInput
    {
		public string Filter { get; set; }


		 public string InjuryNatureInjuryNatureNameFilter { get; set; }

		 		 public string IncidentInjuryEmployeeNameFilter { get; set; }

		 
    }
}