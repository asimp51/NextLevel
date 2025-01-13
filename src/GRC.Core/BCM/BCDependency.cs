using GRC.BCM;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.BCM
{
    [Table("BCDependencies")]
    public class BCDependency : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        [Required]
        public virtual string DependencyType { get; set; }

        public virtual string Description { get; set; }

        public virtual string Comments { get; set; }

        public virtual string Processes { get; set; }

        public virtual string Activity { get; set; }

        public virtual string Vendors { get; set; }

        public virtual string UpDepartments { get; set; }

        public virtual string DNDepartments { get; set; }

        public virtual string EActivity { get; set; }

        public virtual string UActivity { get; set; }

        public virtual string DActivity { get; set; }

        public virtual string EComments { get; set; }

        public virtual string DComments { get; set; }

        public virtual string UComments { get; set; }

        public virtual int? BIProcessId { get; set; }

        [ForeignKey("BIProcessId")]
        public BIProcess BIProcessFk { get; set; }

    }
}