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
    [Table("SalesVisits")]
    [Audited]
    public class SalesVisit : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        public virtual DateTime? VisitDate { get; set; }

        public virtual int? VisitType { get; set; }

        public virtual int? Outcome { get; set; }

        public virtual string Notes { get; set; }

        public virtual long? UserId { get; set; }

        [ForeignKey("UserId")]
        public User UserFk { get; set; }

        public virtual int? SalesCompanyId { get; set; }

        [ForeignKey("SalesCompanyId")]
        public SalesCompany SalesCompanyFk { get; set; }

        public virtual int? ParentId { get; set; }

        [ForeignKey("ParentId")]
        public SalesVisit ParentFk { get; set; }

        public virtual string ActionsJson { get; set; }

        public virtual string ServicesJson { get; set; }

        public virtual bool CouldNotMeet { get; set; }

        public virtual decimal? EstimatedValue { get; set; }

        public virtual int? Currency { get; set; }

        public virtual int? PipelineStatus { get; set; }

        public virtual string ContactsJson { get; set; }

    }
}