using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.BCM
{
    [Table("BusinessImpacts")]
    public class BusinessImpact : FullAuditedEntity, IMayHaveTenant
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
     //   public virtual string AutoCode { get; set; }
        public int? TenantId { get; set; }

        [Required]
        public virtual string Title { get; set; }

        public virtual DateTime? NextReviewDate { get; set; }

        public virtual string Methodology { get; set; }

        public virtual string Purpose { get; set; }

        public virtual string Steps { get; set; }

        public virtual string OrganizationUnits { get; set; }
        public virtual string Teams { get; set; }

        public virtual string DynamicJson { get; set; }

    }
}