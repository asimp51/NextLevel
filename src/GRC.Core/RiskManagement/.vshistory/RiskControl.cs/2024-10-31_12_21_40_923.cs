using GRC.RiskManagement;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.RiskManagement
{
	[Table("RiskControls")]
    public class RiskControl : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual string Description { get; set; }
		
		public virtual string Color { get; set; }
		
		public virtual int? ControlLimit { get; set; }
		

		public virtual int? RiskHazardId { get; set; }
		
        [ForeignKey("RiskHazardId")]
		public RiskHazard RiskHazardFk { get; set; }
		
    }
}