using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inspection.Dtos
{
    public class GetIncidentVehicleDamageForEditOutput
    {
		public CreateOrEditIncidentVehicleDamageDto IncidentVehicleDamage { get; set; }

		public string IncidentVehicleVehicleModel { get; set;}


    }
}