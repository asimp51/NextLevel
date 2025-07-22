using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using GRC.Authorization.Users;

namespace GRC.SalesVisitManager
{
    [Table("AppSalesTargets")]
    public class SalesTarget : FullAuditedEntity<int>, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        public long? UserId { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        public int? SalesTeamId { get; set; }

        [ForeignKey("SalesTeamId")]
        public virtual SalesTeam SalesTeam { get; set; }

        public DateTime Period { get; set; }

        public string TargetType { get; set; } // Monthly, Quarterly, Yearly

        public int VisitTarget { get; set; }

        public int LeadTarget { get; set; }

        public decimal RevenueTarget { get; set; }

        public int VisitAchieved { get; set; }

        public int LeadAchieved { get; set; }

        public decimal RevenueAchieved { get; set; }

        public string Status { get; set; } // Active, Completed, Cancelled

        public string Notes { get; set; }

        public SalesTarget()
        {
            Status = "Active";
            TargetType = "Monthly";
            VisitTarget = 20;
            LeadTarget = 5;
            RevenueTarget = 50000;
            VisitAchieved = 0;
            LeadAchieved = 0;
            RevenueAchieved = 0;
            Period = DateTime.Now;
        }
    }
}