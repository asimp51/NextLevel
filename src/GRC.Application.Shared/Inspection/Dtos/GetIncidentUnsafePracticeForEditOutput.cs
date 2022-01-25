using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inspection.Dtos
{
    public class GetIncidentUnsafePracticeForEditOutput
    {
		public CreateOrEditIncidentUnsafePracticeDto IncidentUnsafePractice { get; set; }

		public string IncidentIncidentName { get; set;}

		public string IncidentUnsafePeopleName { get; set;}


    }
}