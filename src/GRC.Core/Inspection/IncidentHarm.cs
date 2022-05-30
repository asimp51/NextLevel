using GRC.Inspection;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.Inspection
{
	[Table("IncidentHarms")]
    public class IncidentHarm : Entity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual int? HarmId { get; set; }
		

		public virtual int? IncidentId { get; set; }
		
        [ForeignKey("IncidentId")]
		public Incident IncidentFk { get; set; }
		
    }
}