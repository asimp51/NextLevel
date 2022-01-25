using GRC.Inspection;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.Inspection
{
	[Table("IncidentVehicleDamages")]
    public class IncidentVehicleDamage : Entity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual string Name { get; set; }
		
		public virtual int PartId { get; set; }
		

		public virtual int? IncidentVehicleId { get; set; }
		
        [ForeignKey("IncidentVehicleId")]
		public IncidentVehicle IncidentVehicleFk { get; set; }
		
    }
}