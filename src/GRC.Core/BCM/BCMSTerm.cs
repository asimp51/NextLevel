using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.BCM
{
    [Table("BCMSTerms")]
    public class BCMSTerm : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        [Required]
        public virtual string Term { get; set; }

        public virtual string Abbreviation { get; set; }

        public virtual string Explanation { get; set; }

    }
}