using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;

namespace GRC.SalesVisitManager
{
    [Table("AppSalesWeeklyPlanItems")]
    public class SalesWeeklyPlanItem : FullAuditedEntity<int>, IMayHaveTenant
    {
        public const int MaxVisitTypeLength = 50;

        public int? TenantId { get; set; }

        public int SalesWeeklyPlanId { get; set; }

        [ForeignKey("SalesWeeklyPlanId")]
        public virtual SalesWeeklyPlan SalesWeeklyPlan { get; set; }

        [Required]
        public DateTime PlannedDate { get; set; }

        public DateTime? PlannedTime { get; set; }

        public int SalesCompanyId { get; set; }

        [ForeignKey("SalesCompanyId")]
        public virtual SalesCompany SalesCompany { get; set; }

        [Required]
        [StringLength(MaxVisitTypeLength)]
        public string VisitType { get; set; } // new, followup

        public bool IsCompleted { get; set; }

        public int? SalesVisitId { get; set; }

        [ForeignKey("SalesVisitId")]
        public virtual SalesVisit SalesVisit { get; set; }

        public string Notes { get; set; }

        public SalesWeeklyPlanItem()
        {
            IsCompleted = false;
        }
    }
}