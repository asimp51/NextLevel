using GRC.Inspection;
using GRC.Inspection;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.Inspection
{
	[Table("IncidentInjuryTreatments")]
    public class IncidentInjuryTreatment : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			


		public virtual int? IncidentInjuryId { get; set; }
		
        [ForeignKey("IncidentInjuryId")]
		public IncidentInjury IncidentInjuryFk { get; set; }
		
		public virtual int? IncidentTreatmentId { get; set; }
		
        [ForeignKey("IncidentTreatmentId")]
		public IncidentTreatment IncidentTreatmentFk { get; set; }
		
    }
}