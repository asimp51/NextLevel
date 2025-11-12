using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.LookUps
{
	[Table("LTAuditTypes")]
    public class LTAuditType : FullAuditedEntity // Host-level only (shared by all tenants)
    {
			// TenantId removed - this is now host-level data only

        public int? LocationId { get; set; }
        [StringLength(LTAuditTypeConsts.MaxAuditTypeNameLength, MinimumLength = LTAuditTypeConsts.MinAuditTypeNameLength)]
		public virtual string AuditTypeName { get; set; }
		

    }
}