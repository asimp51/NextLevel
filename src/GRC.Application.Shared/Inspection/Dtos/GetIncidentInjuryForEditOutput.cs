using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inspection.Dtos
{
    public class GetIncidentInjuryForEditOutput
    {
		public CreateOrEditIncidentInjuryDto IncidentInjury { get; set; }

		public string UserName { get; set;}

		public string OrganizationUnitDisplayName { get; set;}

		public string LTDesignationDesignationTitle { get; set;}

		public string BodyPartBodyName { get; set;}

		public string InjuryNatureInjuryNatureName { get; set;}

		public string IncidentTreatmentName { get; set;}

		public string InjuryClassificationName { get; set;}

		public string IncidentIncidentName { get; set;}


    }
}