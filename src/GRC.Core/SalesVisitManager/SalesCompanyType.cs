using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;

namespace GRC.SalesVisitManager
{
    [Table("AppSalesCompanyTypes")]
    public class SalesCompanyType : FullAuditedEntity<int>, IMayHaveTenant
    {
        public const int MaxNameLength = 200;

        public int? TenantId { get; set; }

        [Required]
        [StringLength(MaxNameLength)]
        public string Name { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        public bool IsActive { get; set; }

        public virtual ICollection<SalesCompany> SalesCompanies { get; set; }

        public SalesCompanyType()
        {
            IsActive = true;
        }
    }
}