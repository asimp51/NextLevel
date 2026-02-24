using GRC.SalesVisitManager;
using GRC.SalesVisitManager;
using GRC.SalesVisitManager;
using GRC.Authorization.Users;
using GRC.SalesVisitManager;
using GRC.Authorization.Users;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using Abp.Auditing;

namespace GRC.SalesVisitManager
{
    [Table("SalesReminders")]
    [Audited]
    public class SalesReminder : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        public virtual int ReminderType { get; set; }

        public virtual DateTime ReminderDate { get; set; }

        public virtual string Message { get; set; }

        public virtual int Status { get; set; }

        public virtual int Priority { get; set; }

        public virtual int? IsSingle { get; set; }

        public virtual string Email { get; set; }

        public virtual int? RecurrenceType { get; set; }

        public virtual DateTime? RecurrenceEndDate { get; set; }

        public virtual DateTime? SnoozedUntil { get; set; }

        public virtual DateTime? CompletedDate { get; set; }

        public virtual int SalesVisitId { get; set; }

        [ForeignKey("SalesVisitId")]
        public SalesVisit SalesVisitFk { get; set; }

        public virtual int? SalesCompanyId { get; set; }

        [ForeignKey("SalesCompanyId")]
        public SalesCompany SalesCompanyFk { get; set; }

        public virtual int? SalesWeeklyPlanId { get; set; }

        [ForeignKey("SalesWeeklyPlanId")]
        public SalesWeeklyPlan SalesWeeklyPlanFk { get; set; }

        public virtual long? UserId { get; set; }

        [ForeignKey("UserId")]
        public User UserFk { get; set; }

        public virtual int? SalesTeamId { get; set; }

        [ForeignKey("SalesTeamId")]
        public SalesTeam SalesTeamFk { get; set; }

        public virtual long? CompletedByUserId { get; set; }

        [ForeignKey("CompletedByUserId")]
        public User CompletedByUserFk { get; set; }

    }
}