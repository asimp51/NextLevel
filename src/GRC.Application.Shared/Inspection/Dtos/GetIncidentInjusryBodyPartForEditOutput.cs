using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inspection.Dtos
{
    public class GetIncidentInjusryBodyPartForEditOutput
    {
		public CreateOrEditIncidentInjusryBodyPartDto IncidentInjusryBodyPart { get; set; }

		public string IncidentInjuryDescription { get; set;}

		public string BodyPartBodyName { get; set;}


    }
}