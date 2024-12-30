using GRC.BCM;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.BCM
{
    [Table("BIProcesses")]
    public class BIProcess : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        public virtual string Title { get; set; }

        public virtual string Description { get; set; }

        public virtual int? BIDepartmentId { get; set; }

        [ForeignKey("BIDepartmentId")]
        public BIDepartment BIDepartmentFk { get; set; }

    }
}