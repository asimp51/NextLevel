using GRC.Authorization.Users;
using GRC.BCM;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.BCM
{
    [Table("BIGenerals")]
    public class BIGeneral : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        public virtual string Description { get; set; }

        public virtual string PeakPeriod { get; set; }

        public virtual string MinimumLevel { get; set; }

        public virtual string PrimaryLocation { get; set; }

        public virtual int? IsRemoteWorkPosibble { get; set; }

        public virtual string Teams { get; set; }

        public virtual int? FTEMax { get; set; }

        public virtual int? FTEMin { get; set; }

        public virtual long? ProcessOwner { get; set; }

        [ForeignKey("ProcessOwner")]
        public User ProcessOwnerFk { get; set; }

        public virtual int? BIProcessId { get; set; }

        [ForeignKey("BIProcessId")]
        public BIProcess BIProcessFk { get; set; }

    }
}