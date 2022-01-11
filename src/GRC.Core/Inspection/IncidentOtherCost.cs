using GRC.Inspection;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.Inspection
{
	[Table("IncidentOtherCosts")]
    public class IncidentOtherCost : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual decimal? Cost { get; set; }
		
		public virtual string Description { get; set; }
		

		public virtual int? IncidentCostHeadId { get; set; }
		
        [ForeignKey("IncidentCostHeadId")]
		public IncidentCostHead IncidentCostHeadFk { get; set; }
		
    }
}