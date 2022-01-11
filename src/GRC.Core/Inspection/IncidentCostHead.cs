using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.Inspection
{
	[Table("IncidentCostHeads")]
    public class IncidentCostHead : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual string HeadName { get; set; }
		
		public virtual string Description { get; set; }


		public virtual int? IncidentEstimatorId { get; set; }

		[ForeignKey("IncidentEstimatorId")]
		public IncidentEstimator IncidentEstimatorFk { get; set; }

	}
}