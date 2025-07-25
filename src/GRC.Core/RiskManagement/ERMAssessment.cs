using Abp.Organizations;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using Abp.Auditing;

namespace GRC.RiskManagement
{
    [Table("ERMAssessments")]
    [Audited]
    public class ERMAssessment : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        [Required]
        public virtual string Title { get; set; }

        public virtual string Team { get; set; }

        public virtual int? Immature { get; set; }

        public virtual int? Optimised { get; set; }

        public virtual int? Managed { get; set; }

        public virtual int? Performed { get; set; }

        public virtual int? Aware { get; set; }

        public virtual string Notes { get; set; }

        public virtual long? OrganizationUnitId { get; set; }

        [ForeignKey("OrganizationUnitId")]
        public OrganizationUnit OrganizationUnitFk { get; set; }

    }
}