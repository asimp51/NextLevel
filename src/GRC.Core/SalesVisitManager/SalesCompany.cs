using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;

namespace GRC.SalesVisitManager
{
    [Table("AppSalesCompanies")]
    public class SalesCompany : FullAuditedEntity<int>, IMayHaveTenant
    {
        public const int MaxNameLength = 200;
        public const int MaxAddressLength = 500;
        public const int MaxContactPersonLength = 200;
        public const int MaxDesignationLength = 200;
        public const int MaxPhoneLength = 50;
        public const int MaxEmailLength = 200;

        public int? TenantId { get; set; }

        [Required]
        [StringLength(MaxNameLength)]
        public string Name { get; set; }

        public int? SalesAreaId { get; set; }

        [ForeignKey("SalesAreaId")]
        public virtual SalesArea SalesArea { get; set; }

        public int? SalesCompanyTypeId { get; set; }

        [ForeignKey("SalesCompanyTypeId")]
        public virtual SalesCompanyType SalesCompanyType { get; set; }

        [StringLength(MaxAddressLength)]
        public string Address { get; set; }

        [StringLength(MaxContactPersonLength)]
        public string ContactPerson { get; set; }

        [StringLength(MaxDesignationLength)]
        public string Designation { get; set; }

        [StringLength(MaxPhoneLength)]
        public string Phone { get; set; }

        [StringLength(MaxEmailLength)]
        public string Email { get; set; }

        public int InterestLevel { get; set; } // 0-100

        public double? Latitude { get; set; }

        public double? Longitude { get; set; }

        public DateTime? LastVisitDate { get; set; }

        public bool IsActive { get; set; }

        public string Notes { get; set; }

        public virtual ICollection<SalesVisit> SalesVisits { get; set; }

        public SalesCompany()
        {
            IsActive = true;
            InterestLevel = 0;
        }
    }
}