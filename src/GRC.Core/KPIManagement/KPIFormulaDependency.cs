using GRC.KPIManagement;
using GRC.KPIManagement;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.KPIManagement
{
    [Table("KPIFormulaDependencies")]
    public class KPIFormulaDependency : Entity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        public virtual int? ParentKPIId { get; set; }

        [ForeignKey("ParentKPIId")]
        public KPI ParentKPIFk { get; set; }

        public virtual int? DependentKPIId { get; set; }

        [ForeignKey("DependentKPIId")]
        public KPI DependentKPIFk { get; set; }

    }
}