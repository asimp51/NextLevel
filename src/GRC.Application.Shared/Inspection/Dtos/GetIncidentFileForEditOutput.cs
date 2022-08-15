using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inspection.Dtos
{
    public class GetIncidentFileForEditOutput
    {
		public CreateOrEditIncidentFileDto IncidentFile { get; set; }

		public string IncidentIncidentName { get; set;}


    }
}