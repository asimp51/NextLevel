using GRC.Authorization.Users;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using Abp.Auditing;

namespace GRC.SalesVisitManager
{
    [Table("SalesWeeklyPlans")]
    [Audited]
    public class SalesWeeklyPlan : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        public virtual DateTime? WeekStartDate { get; set; }

        public virtual DateTime? WeekEndDate { get; set; }

        public virtual int? DailyVisitTarget { get; set; }

        public virtual int? NewVisitRatio { get; set; }

        public virtual bool OptimizeRoute { get; set; }

        public virtual int? Status { get; set; }

        public virtual string PlanName { get; set; }

        public virtual string Notes { get; set; }

        /// <summary>JSON storing filter context: filterType, salesTeamId, areaIds, sectorIds</summary>
        public virtual string FilterContext { get; set; }

        public virtual long? UserId { get; set; }

        [ForeignKey("UserId")]
        public User UserFk { get; set; }

        public virtual int? SalesTeamId { get; set; }

        [ForeignKey("SalesTeamId")]
        public SalesTeam SalesTeamFk { get; set; }

    }
}