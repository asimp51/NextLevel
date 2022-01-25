
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inspection.Dtos
{
    public class CreateOrEditIncidentVehicleDamageDto : EntityDto<int?>
    {

		public string Name { get; set; }
		
		
		public int PartId { get; set; }
		
		
		 public int? IncidentVehicleId { get; set; }
		 
		 
    }
}