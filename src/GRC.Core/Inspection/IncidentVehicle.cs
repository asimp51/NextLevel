using GRC.Inspection;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.Inspection
{
	[Table("IncidentVehicles")]
    public class IncidentVehicle : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual string VehicleMake { get; set; }
		
		public virtual string VehicleModel { get; set; }
		
		public virtual string VehicleRegistration { get; set; }
		
		public virtual string VehicleColor { get; set; }
		
		public virtual string VehicleVIN { get; set; }
		
		public virtual string DriverName { get; set; }
		
		public virtual string LicenseNo { get; set; }
		

		public virtual int? IncidentId { get; set; }
		
        [ForeignKey("IncidentId")]
		public Incident IncidentFk { get; set; }
		
    }
}