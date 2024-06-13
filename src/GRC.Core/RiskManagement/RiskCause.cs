using GRC.RiskManagement;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using Abp.Auditing;

namespace GRC.RiskManagement
{
    [Table("RiskCauses")]
    [Audited]
    public class RiskCause : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        public virtual string Cause { get; set; }

        public virtual int? RiskHazardId { get; set; }

        [ForeignKey("RiskHazardId")]
        public RiskHazard RiskHazardFk { get; set; }

    }
}