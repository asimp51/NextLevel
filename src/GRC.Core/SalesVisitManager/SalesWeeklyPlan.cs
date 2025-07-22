using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using GRC.Authorization.Users;

namespace GRC.SalesVisitManager
{
    [Table("AppSalesWeeklyPlans")]
    public class SalesWeeklyPlan : FullAuditedEntity<int>, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        [Required]
        public DateTime WeekStartDate { get; set; }

        public DateTime WeekEndDate { get; set; }

        public long UserId { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        public int DailyVisitTarget { get; set; }

        public int NewVisitRatio { get; set; } // 0-100

        public bool OptimizeRoute { get; set; }

        public string Status { get; set; } // Draft, Active, Completed

        public string Notes { get; set; }

        public virtual ICollection<SalesWeeklyPlanItem> SalesWeeklyPlanItems { get; set; }

        public SalesWeeklyPlan()
        {
            OptimizeRoute = true;
            Status = "Draft";
            DailyVisitTarget = 3;
            NewVisitRatio = 60;
        }
    }
}