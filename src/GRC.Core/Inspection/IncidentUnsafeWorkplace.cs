using GRC.Inspection;
using GRC.Inspection;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.Inspection
{
	[Table("IncidentUnsafeWorkplaces")]
    public class IncidentUnsafeWorkplace : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			


		public virtual int? IncidentId { get; set; }
		
        [ForeignKey("IncidentId")]
		public Incident IncidentFk { get; set; }
		
		public virtual int? IncidentUnsafeConditionId { get; set; }
		
        [ForeignKey("IncidentUnsafeConditionId")]
		public IncidentUnsafeCondition IncidentUnsafeConditionFk { get; set; }
		
    }
}