
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inspection.Dtos
{
    public class CreateOrEditIncidentVehicleDto : EntityDto<int?>
    {

		public string VehicleMake { get; set; }
		
		
		public string VehicleModel { get; set; }
		
		
		public string VehicleRegistration { get; set; }
		
		
		public string VehicleColor { get; set; }
		
		
		public string VehicleVIN { get; set; }
		
		
		public string DriverName { get; set; }
		
		
		public string LicenseNo { get; set; }
		
		
		 public int? IncidentId { get; set; }

      

    }
}