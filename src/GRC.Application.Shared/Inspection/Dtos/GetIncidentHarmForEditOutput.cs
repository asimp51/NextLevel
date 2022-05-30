using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inspection.Dtos
{
    public class GetIncidentHarmForEditOutput
    {
		public CreateOrEditIncidentHarmDto IncidentHarm { get; set; }

		public string IncidentIncidentName { get; set;}


    }
}