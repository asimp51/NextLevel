using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.InternalAudit
{
	[Table("InternalAuditActivityAuditTeams")]
    public class InternalAuditActivityAuditTeam : Entity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual int InternalAuditActivityId { get; set; }
		
		public virtual long AuditTeamId { get; set; }
		

    }
}