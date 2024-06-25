using GRC.RiskManagement;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using Abp.Auditing;

namespace GRC.RiskManagement
{
    [Table("RiskPostMitigations")]
    [Audited]
    public class RiskPostMitigation : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        public virtual string Description { get; set; }

        public virtual int? RiskHazardId { get; set; }

        [ForeignKey("RiskHazardId")]
        public RiskHazard RiskHazardFk { get; set; }

        public virtual int? Type { get; set; }


    }
}