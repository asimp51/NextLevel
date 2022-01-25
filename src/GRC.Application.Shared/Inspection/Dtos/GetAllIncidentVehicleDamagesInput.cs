using Abp.Application.Services.Dto;
using System;

namespace GRC.Inspection.Dtos
{
    public class GetAllIncidentVehicleDamagesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string NameFilter { get; set; }

		public int? MaxPartIdFilter { get; set; }
		public int? MinPartIdFilter { get; set; }


		 public string IncidentVehicleVehicleModelFilter { get; set; }

		 
    }
}