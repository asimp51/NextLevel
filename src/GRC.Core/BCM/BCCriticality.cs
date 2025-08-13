using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.BCM
{
    [Table("BCCriticalities")]
    public class BCCriticality : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        public virtual int Priority { get; set; }

        [Required]
        public virtual string Description { get; set; }
        public virtual int? RTONumber { get; set; }

        public virtual int? RTOSign { get; set; }

        public virtual int? RRORange { get; set; }
        public virtual bool RTOPrioritize { get; set; }

        public virtual int? MTPDNumber { get; set; }

        public virtual int? MTPDSign { get; set; }

        public virtual int? MTPDRange { get; set; }
        public virtual bool MTPDPrioritize { get; set; }

        public virtual bool Prioritize { get; set; }


    }
}