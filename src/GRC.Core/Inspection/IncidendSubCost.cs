using GRC.Inspection;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.Inspection
{
	[Table("IncidendSubCosts")]
    public class IncidendSubCost : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual int? Who { get; set; }
		
		public virtual int? HowMany { get; set; }
		
		public virtual int? HowLong { get; set; }
		public virtual string Duration { get; set; }
		public virtual string Second { get; set; }


		public virtual int? IncidentCostHeadId { get; set; }
		
        [ForeignKey("IncidentCostHeadId")]
		public IncidentCostHead IncidentCostHeadFk { get; set; }
		
    }
}