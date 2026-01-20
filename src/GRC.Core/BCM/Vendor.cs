using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.BCM
{
    [Table("Vendors")]
    public class Vendor : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        public virtual string SupplierName { get; set; }

        public virtual string Services { get; set; }

        public virtual string Location { get; set; }

        public virtual int? IsCritical { get; set; }

        public virtual string PrimaryAddress { get; set; }

        public virtual string SecondaryAddress { get; set; }

        public virtual string PrimaryContactPerson { get; set; }

        public virtual string SecondaryContactPerson { get; set; }

        public virtual string PrimaryPhone { get; set; }

        public virtual string SecondaryPhone { get; set; }

        public virtual string PrimaryEmail { get; set; }

        public virtual string SecondaryEmail { get; set; }
        public virtual string PrimaryResource { get; set; }
        public virtual string BackupResource { get; set; }


        public virtual string TaxId { get; set; }

        public virtual int? VendorType { get; set; }

    }
}