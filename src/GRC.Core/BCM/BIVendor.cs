using GRC.BCM;
using GRC.BCM;
using GRC.BCM;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.BCM
{
    [Table("BIVendors")]
    public class BIVendor : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        public virtual string NondeliveryConsequences { get; set; }

        public virtual int? SLA { get; set; }

        public virtual int? BIProcessId { get; set; }

        [ForeignKey("BIProcessId")]
        public BIProcess BIProcessFk { get; set; }

        public virtual int? VendorId { get; set; }

        [ForeignKey("VendorId")]
        public Vendor VendorFk { get; set; }

        public virtual int? BackUpVendorId { get; set; }

        [ForeignKey("BackUpVendorId")]
        public Vendor BackUpVendorFk { get; set; }

    }
}