
using System;
using Abp.Application.Services.Dto;

namespace GRC.Inspection.Dtos
{
    public class IncidentVehicleDamageDto : EntityDto
    {
		public string Name { get; set; }

		public int PartId { get; set; }


		 public int? IncidentVehicleId { get; set; }

		 
    }
}