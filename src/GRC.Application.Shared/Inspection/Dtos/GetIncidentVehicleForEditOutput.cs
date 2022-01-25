using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inspection.Dtos
{
    public class GetIncidentVehicleForEditOutput
    {
		public CreateOrEditIncidentVehicleDto IncidentVehicle { get; set; }

		public string IncidentIncidentName { get; set;}


    }
}