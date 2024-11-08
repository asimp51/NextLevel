using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.InternalAudit
{
	[Table("InternalAuditActivityAuditors")]
    public class InternalAuditActivityAuditor : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }


        public virtual int InternalAuditActivityId { get; set; }
		[ForeignKey("InternalAuditActivityId")]
		public InternalAuditActivity InternalAuditActivityFk { get; set; }

		public virtual long AuditorId { get; set; }
		

    }
}