using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using Abp.Auditing;

namespace GRC.BCM
{
    [Table("BCRevoveryStrategies")]
    [Audited]
    public class BCRevoveryStrategy : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        [Required]
        public virtual string Title { get; set; }
        public int? Category { get; set; }

        public virtual string Description { get; set; }

    }
}