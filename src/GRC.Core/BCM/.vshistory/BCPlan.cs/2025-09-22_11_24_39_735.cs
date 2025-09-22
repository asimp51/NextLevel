using GRC.LookUps;
using GRC.BCM;
using GRC.BCM;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using Abp.Auditing;

namespace GRC.BCM
{
    [Table("BCPlans")]
    [Audited]
    public class BCPlan : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        [Required]
        public virtual string Title { get; set; }

        public virtual string Description { get; set; }

        public virtual string Scope { get; set; }

        public virtual string Objective { get; set; }

        public virtual string Responsibilities { get; set; }

        public virtual string Criteria { get; set; }

        public virtual string DisruptionJson { get; set; }
        public virtual string CommunicationJson { get; set; }

        public virtual string LinkedProcess { get; set; }

        public virtual string RecoveryStrategies { get; set; }
        public virtual string RecoveryStrategyDetail { get; set; }

        public virtual string Teams { get; set; }

        public virtual int? TblTeamId { get; set; }
        public virtual string FilePath { get; set; }
        public virtual string FileExtension { get; set; }

        public virtual string FileName { get; set; }

        public virtual int? FileSize { get; set; }

        public bool IsAttachment { get; set; }

        [ForeignKey("TblTeamId")]
        public TblTeam TblTeamFk { get; set; }

        public virtual int? BCRevoveryStrategyId { get; set; }

        [ForeignKey("BCRevoveryStrategyId")]
        public BCRevoveryStrategy BCRevoveryStrategyFk { get; set; }

        public virtual int? BIProcessId { get; set; }

        [ForeignKey("BIProcessId")]
        public BIProcess BIProcessFk { get; set; }

        public virtual string BIProcessIds { get; set; }

        public virtual string DependencyJson { get; set; }
        public virtual string TeamsIds { get; set; }

        public virtual long? UserId { get; set; }
        public virtual string DynamicJson { get; set; }

        public virtual string BCPRoleIds { get; set; }
        public virtual string BackUBCPRoleIds { get; set; }
        public virtual string VendorsIds { get; set; }



    }
}