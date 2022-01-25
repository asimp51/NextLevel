using Abp.Application.Services.Dto;
using System;

namespace GRC.Inspection.Dtos
{
    public class GetAllIncidentVehiclesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string VehicleMakeFilter { get; set; }

		public string VehicleModelFilter { get; set; }

		public string VehicleRegistrationFilter { get; set; }

		public string VehicleColorFilter { get; set; }

		public string VehicleVINFilter { get; set; }

		public string DriverNameFilter { get; set; }

		public string LicenseNoFilter { get; set; }


		 public string IncidentIncidentNameFilter { get; set; }

		 
    }
}