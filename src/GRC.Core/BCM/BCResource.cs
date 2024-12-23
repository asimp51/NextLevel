using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.BCM
{
    [Table("BCResources")]
    public class BCResource : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        [Required]
        public virtual string ResourceCategory { get; set; }

        public virtual string Description { get; set; }

        public virtual string Subcategory { get; set; }

        public virtual string Icon { get; set; }

        public virtual string Color { get; set; }

    }
}