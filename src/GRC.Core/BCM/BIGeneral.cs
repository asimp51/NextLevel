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

        public virtual string DependencyType { get; set; }

        public virtual string DependencyDescription { get; set; }

        public virtual string Comments { get; set; }

        public virtual string Processes { get; set; }

        public virtual string Activity { get; set; }

        public virtual string Vendors { get; set; }

        public virtual string UpDepartments { get; set; }

        public virtual string DNDepartments { get; set; }
        public virtual string UpProcesses { get; set; }

        public virtual string DNProcesses { get; set; }
        public virtual string EActivity { get; set; }

        public virtual string UActivity { get; set; }

        public virtual string DActivity { get; set; }

        public virtual string EComments { get; set; }

        public virtual string DComments { get; set; }

        public virtual string UComments { get; set; }
        public virtual string Rationale { get; set; }
        public virtual string DynamicJson { get; set; }

        public virtual string RTO { get; set; }
        public virtual string MTPD { get; set; }
        public virtual string MBCO { get; set; }
        public virtual string ImpactMatrix { get; set; }

        public virtual string WorsePossibleTimeOfDisruption { get; set; }

        public virtual string ResourcesJson { get; set; }
        public virtual string DependenciesJson { get; set; }


        public virtual string UpstreamDependenciesJson { get; set; }

        public virtual string DownstreamDependenciesJson { get; set; }
        public virtual string ExternalDependenciesJson { get; set; }

        

    }
}