using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using GRC.Authorization.Users;

namespace GRC.SalesVisitManager
{
    [Table("AppSalesVisits")]
    public class SalesVisit : FullAuditedEntity<int>, IMayHaveTenant
    {
        public const int MaxVisitTypeLength = 50;

        public int? TenantId { get; set; }

        [Required]
        public DateTime VisitDate { get; set; }

        public long UserId { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        public int SalesCompanyId { get; set; }

        [ForeignKey("SalesCompanyId")]
        public virtual SalesCompany SalesCompany { get; set; }

        [Required]
        [StringLength(MaxVisitTypeLength)]
        public string VisitType { get; set; } // new, followup

        public int Outcome { get; set; } // 0, 20, 40, 60, 80, 100

        public string Notes { get; set; }

        public virtual ICollection<SalesVisitService> SalesVisitServices { get; set; }

        public SalesVisit()
        {
            VisitDate = DateTime.Now;
            Outcome = 0;
        }
    }
}