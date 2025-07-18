using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;

namespace GRC.SalesVisitManager
{
    [Table("AppSalesVisitServices")]
    public class SalesVisitService : FullAuditedEntity<int>, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        public int SalesVisitId { get; set; }

        [ForeignKey("SalesVisitId")]
        public virtual SalesVisit SalesVisit { get; set; }

        public int SalesServiceId { get; set; }

        [ForeignKey("SalesServiceId")]
        public virtual SalesService SalesService { get; set; }

        public bool IsDiscussed { get; set; }

        public string Notes { get; set; }

        public SalesVisitService()
        {
            IsDiscussed = true;
        }
    }
}