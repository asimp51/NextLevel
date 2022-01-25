using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inspection.Dtos
{
    public class GetIncidentinjuryNatureForEditOutput
    {
		public CreateOrEditIncidentinjuryNatureDto IncidentinjuryNature { get; set; }

		public string InjuryNatureInjuryNatureName { get; set;}

		public string IncidentInjuryEmployeeName { get; set;}


    }
}