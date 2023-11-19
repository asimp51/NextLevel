using GRC.KPIManagement;
using GRC.RiskManagement;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.Common
{
    [Table("KPIRisks")]
    public class KPIRisk : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        public virtual int? KPIId { get; set; }

        [ForeignKey("KPIId")]
        public KPI KPIFk { get; set; }

        public virtual int? RiskId { get; set; }

        [ForeignKey("RiskId")]
        public RiskHazard RiskFk { get; set; }

    }
}