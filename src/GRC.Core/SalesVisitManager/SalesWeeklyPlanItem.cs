using GRC.SalesVisitManager;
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
    [Table("SalesWeeklyPlanItems")]
    [Audited]
    public class SalesWeeklyPlanItem : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        public virtual DateTime? PlannedDate { get; set; }

        public virtual DateTime? PlannedTime { get; set; }

        public virtual int? VisitType { get; set; }

        public virtual bool IsCompleted { get; set; }

        public virtual bool IsUnplanned { get; set; }

        public virtual string Notes { get; set; }

        public virtual int? SalesVisitId { get; set; }

        [ForeignKey("SalesVisitId")]
        public SalesVisit SalesVisitFk { get; set; }

        public virtual int? SalesWeeklyPlanId { get; set; }

        [ForeignKey("SalesWeeklyPlanId")]
        public SalesWeeklyPlan SalesWeeklyPlanFk { get; set; }

        public virtual int? SalesCompanyId { get; set; }

        [ForeignKey("SalesCompanyId")]
        public SalesCompany SalesCompanyFk { get; set; }

    }
}