using GRC.BCM;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.BCM
{
    [Table("BCSoftwares")]
    public class BCSoftware : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        [Required]
        public virtual string ApplicationName { get; set; }

        public virtual int? IsCritical { get; set; }

        public virtual int? VendorId { get; set; }

        [ForeignKey("VendorId")]
        public Vendor VendorFk { get; set; }

    }
}