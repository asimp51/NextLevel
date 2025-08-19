using GRC.SalesVisitManager;
using GRC.SalesVisitManager;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using Abp.Auditing;

namespace GRC.SalesVisitManager
{
    [Table("SalesVisitServices")]
    [Audited]
    public class SalesVisitService : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        public virtual bool IsDiscussed { get; set; }

        public virtual string Notes { get; set; }

        public virtual int? SalesVisitId { get; set; }

        [ForeignKey("SalesVisitId")]
        public SalesVisit SalesVisitFk { get; set; }

        public virtual int? SalesServiceId { get; set; }

        [ForeignKey("SalesServiceId")]
        public SalesService SalesServiceFk { get; set; }

    }
}