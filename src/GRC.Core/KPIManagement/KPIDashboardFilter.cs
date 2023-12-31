using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.KPIManagement
{
    [Table("KPIDashboardFilters")]
    public class KPIDashboardFilter : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        public virtual DateTime? FirstStartDate { get; set; }
        public virtual string Name { get; set; }

        public virtual DateTime? SecondStartDate { get; set; }
        public virtual string DashboardGuid { get; set; }

        public virtual DateTime? FirstEndDate { get; set; }

        public virtual DateTime? SecondEndDate { get; set; }

        public virtual string UserList { get; set; }

        public virtual string ChartType { get; set; }

        public virtual int? Frequency { get; set; }

        public virtual int? FirstKPIId { get; set; }

        public virtual int? SecondKPIId { get; set; }

        public virtual bool ShowTarget { get; set; }

        public virtual bool ShowAverage { get; set; }

        public virtual bool ShowValue { get; set; }

        public virtual bool ShowCumulative { get; set; }
        public virtual bool Invert { get; set; }

    }
}