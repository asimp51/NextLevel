using GRC.RiskManagement;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using Abp.Auditing;

namespace GRC.RiskManagement
{
    [Table("RiskConsequences")]
    [Audited]
    public class RiskConsequence : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        public virtual string Consequence { get; set; }

        public virtual int? RiskHazardId { get; set; }

        [ForeignKey("RiskHazardId")]
        public RiskHazard RiskHazardFk { get; set; }

    }
}