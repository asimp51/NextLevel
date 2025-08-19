using GRC.Authorization.Users;
using GRC.SalesVisitManager;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using Abp.Auditing;

namespace GRC.SalesVisitManager
{
    [Table("SalesTargets")]
    [Audited]
    public class SalesTarget : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        public virtual DateTime? To { get; set; }

        public virtual DateTime? From { get; set; }

        public virtual DateTime? Period { get; set; }

        public virtual int? TargetType { get; set; }

        public virtual int? VisitTarget { get; set; }

        public virtual int? LeadTarget { get; set; }

        public virtual decimal? RevenueTarget { get; set; }

        public virtual int? VisitAchieved { get; set; }

        public virtual int? LeadAchieved { get; set; }

        public virtual decimal? RevenueAchieved { get; set; }

        public virtual int? Status { get; set; }

        public virtual string Notes { get; set; }

        public virtual long UserId { get; set; }

        [ForeignKey("UserId")]
        public User UserFk { get; set; }

        public virtual int? SalesTeamId { get; set; }

        [ForeignKey("SalesTeamId")]
        public SalesTeam SalesTeamFk { get; set; }

    }
}