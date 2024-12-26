using GRC.BCM;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.BCM
{
    [Table("BIDepartments")]
    public class BIDepartment : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        public virtual string Department { get; set; }

        public virtual int BusinessImpactId { get; set; }

        [ForeignKey("BusinessImpactId")]
        public BusinessImpact BusinessImpactFk { get; set; }

    }
}