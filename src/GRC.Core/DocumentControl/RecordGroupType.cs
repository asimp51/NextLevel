using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.DocumentControl
{
    [Table("RecordGroupTypes")]
    public class RecordGroupType : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }
        public int? LocationId { get; set; }

        [Required]
        public virtual string Name { get; set; }

        public virtual string Description { get; set; }

    }
}