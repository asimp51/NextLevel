using Abp.Application.Services.Dto;
using System;

namespace GRC.CalibrationManagement.Dtos
{
    public class GetAllEquipmentsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string EquipmentNameFilter { get; set; }

		public string ModelNoFilter { get; set; }

		public string ManufacturerNameFilter { get; set; }

		public long? MaxLocationFilter { get; set; }
		public long? MinLocationFilter { get; set; }

		public string ManufacturerSerialFilter { get; set; }

		public DateTime? MaxPurchaseDateFilter { get; set; }
		public DateTime? MinPurchaseDateFilter { get; set; }



    }
}