using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;

namespace GRC.SalesVisitManager
{
    [Table("AppSalesTargets")]
    public class SalesTarget : FullAuditedEntity<int>, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        public int? SalesUserId { get; set; }

        [ForeignKey("SalesUserId")]
        public virtual SalesUser SalesUser { get; set; }

        public int? SalesTeamId { get; set; }

        [ForeignKey("SalesTeamId")]
        public virtual SalesTeam SalesTeam { get; set; }

        public int WeeklyVisitTarget { get; set; }

        public int DailyVisitTarget { get; set; }

        public int NewVisitRatio { get; set; } // 0-100

        public int SuccessRateTarget { get; set; } // 0-100

        public DateTime EffectiveDate { get; set; }

        public bool IsActive { get; set; }

        public SalesTarget()
        {
            IsActive = true;
            WeeklyVisitTarget = 15;
            DailyVisitTarget = 3;
            NewVisitRatio = 60;
            SuccessRateTarget = 70;
            EffectiveDate = DateTime.Now;
        }
    }
}