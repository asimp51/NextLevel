using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using GRC.Authorization.Users;

namespace GRC.SalesVisitManager
{
    [Table("AppSalesUsers")]
    public class SalesUser : FullAuditedEntity<int>, IMayHaveTenant
    {
        public const int MaxRoleLength = 50;

        public int? TenantId { get; set; }

        public long UserId { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        public int? SalesTeamId { get; set; }

        [ForeignKey("SalesTeamId")]
        public virtual SalesTeam SalesTeam { get; set; }

        [Required]
        [StringLength(MaxRoleLength)]
        public string Role { get; set; } // Sales, Manager, Admin

        public bool IsActive { get; set; }

        public virtual ICollection<SalesVisit> SalesVisits { get; set; }
        public virtual ICollection<SalesWeeklyPlan> SalesWeeklyPlans { get; set; }

        public SalesUser()
        {
            IsActive = true;
        }
    }
}