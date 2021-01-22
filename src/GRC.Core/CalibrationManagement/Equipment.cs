using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.CalibrationManagement
{
	[Table("Equipments")]
    public class Equipment : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual string EquipmentName { get; set; }
		
		public virtual string ModelNo { get; set; }
		
		public virtual string ManufacturerName { get; set; }
		
		public virtual long Location { get; set; }
		
		public virtual string ManufacturerSerial { get; set; }
		
		public virtual DateTime PurchaseDate { get; set; }
		

    }
}