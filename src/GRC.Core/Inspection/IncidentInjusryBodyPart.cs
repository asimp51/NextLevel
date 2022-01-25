using GRC.Inspection;
using GRC.Inspection;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.Inspection
{
	[Table("IncidentInjusryBodyParts")]
    public class IncidentInjusryBodyPart : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			


		public virtual int? IncidentInjuryId { get; set; }
		
        [ForeignKey("IncidentInjuryId")]
		public IncidentInjury IncidentInjuryFk { get; set; }
		
		public virtual int? BodyPartId { get; set; }
		
        [ForeignKey("BodyPartId")]
		public BodyPart BodyPartFk { get; set; }
		
    }
}