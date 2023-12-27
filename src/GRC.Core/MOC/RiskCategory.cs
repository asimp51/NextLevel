using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.MOC
{
    [Table("RiskCategories")]
    public class RiskCategory : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }
        public int? LocationId { get; set; }


        [Required]
        public virtual string Title { get; set; }

        public virtual string Description { get; set; }
        public virtual bool IsStatic { get; set; }


    }
}