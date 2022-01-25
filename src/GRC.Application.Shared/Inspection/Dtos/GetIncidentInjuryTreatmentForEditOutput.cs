using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inspection.Dtos
{
    public class GetIncidentInjuryTreatmentForEditOutput
    {
		public CreateOrEditIncidentInjuryTreatmentDto IncidentInjuryTreatment { get; set; }

		public string IncidentInjuryEmployeeName { get; set;}

		public string IncidentTreatmentName { get; set;}


    }
}