using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.InternalAudit
{
	[Table("InternalAuditPlanAuditTeams")]
    public class InternalAuditPlanAuditTeam : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }


        public virtual int InternalAuditPlanId { get; set; }
		[ForeignKey("InternalAuditPlanId")]
		public InternalAuditPlan InternalAuditPlanFk { get; set; }
		public virtual long AuditTeamId { get; set; }
		

    }
}