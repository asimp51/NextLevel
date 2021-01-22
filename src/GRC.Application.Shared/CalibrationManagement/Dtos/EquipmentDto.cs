
using System;
using Abp.Application.Services.Dto;

namespace GRC.CalibrationManagement.Dtos
{
    public class EquipmentDto : EntityDto
    {
		public string EquipmentName { get; set; }

		public string ModelNo { get; set; }

		public string ManufacturerName { get; set; }

		public long Location { get; set; }

		public string ManufacturerSerial { get; set; }

		public DateTime PurchaseDate { get; set; }



    }
}