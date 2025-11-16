using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GRC.LookUps
{
	[Table("LTAuditTypes")]
    public class LTAuditType : FullAuditedEntity,IMayHaveTenant, IMultiLingualEntity<AutidTypeTranslate>// Host-level only (shared by all tenants)
    {
        // TenantId removed - this is now host-level data only
        public virtual string DefaultAuditTypeName { get; set; }

        public ICollection<AutidTypeTranslate> Translations { get; set; }
        public int? TenantId { get; set; }



    }
}