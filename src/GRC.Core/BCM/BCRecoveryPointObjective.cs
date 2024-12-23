using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.BCM
{
    [Table("BCRecoveryPointObjectives")]
    public class BCRecoveryPointObjective : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        public virtual string Title { get; set; }

        public virtual string Description { get; set; }

        public virtual int? RPONumber { get; set; }

        public virtual int? RPOSign { get; set; }

        public virtual int? RPORange { get; set; }

    }
}