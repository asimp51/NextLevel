using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.RiskManagement
{
	[Table("RiskChangeReasons")]
    public class RiskChangeReason : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual string Title { get; set; }
		
		public virtual string Description { get; set; }

        public virtual int? RiskHazardId { get; set; }

        [ForeignKey("RiskHazardId")]
        public RiskHazard RiskHazardFk { get; set; }


    }
}