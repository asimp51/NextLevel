using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.KPIManagement
{
    [Table("KPICategories")]
    public class KPICategory : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }
        public int? LocationId { get; set; }

        [Required]
        public virtual string Name { get; set; }

        public virtual string Description { get; set; }

    }
}