using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.LookUps
{
    [Table("Locations")]
    public class Location : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        public virtual string Title { get; set; }
        public int? SectorId { get; set; }
        public virtual string Description { get; set; }

        public virtual string Address { get; set; }

    }
}