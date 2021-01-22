
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.CalibrationManagement.Dtos
{
    public class CreateOrEditEquipmentDto : EntityDto<int?>
    {

		public string EquipmentName { get; set; }
		
		
		public string ModelNo { get; set; }
		
		
		public string ManufacturerName { get; set; }
		
		
		public long Location { get; set; }
		
		
		public string ManufacturerSerial { get; set; }
		
		
		public DateTime PurchaseDate { get; set; }
		
		

    }
}