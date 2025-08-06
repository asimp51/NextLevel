using GRC.KPIManagement;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using Abp.Auditing;

namespace GRC.KPIManagement
{
    [Table("KPIEntries")]
    [Audited]
    public class KPIEntry : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        public virtual decimal? DataValue { get; set; }
        public virtual decimal? TargetValue { get; set; }

        public virtual DateTime EntryDate { get; set; }

        public virtual string Frequency { get; set; }

        public virtual int? KPIId { get; set; }

        [ForeignKey("KPIId")]
        public KPI KPIFk { get; set; }

    }
}