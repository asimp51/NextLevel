using Abp.Organizations;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using Abp.Auditing;
using GRC.Authorization.Users;
using GRC.DocumentControl;
using System.Collections.Generic;

namespace GRC.KPIManagement
{
    [Table("KPIs")]
    [Audited]
    public class KPI : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        [Required]
        public virtual string KPIName { get; set; }

        public virtual string Description { get; set; }

        public virtual int? Frequency { get; set; }

        public virtual int? Metric { get; set; }
		public virtual string MetricName { get; set; }
		public string AssignedTos { get; set; }

		public virtual int Visualization { get; set; }

        public virtual decimal? StartValue { get; set; }

        public virtual decimal? TargetValue { get; set; }

        public virtual int? ThresholdsStart { get; set; }

        public virtual int? ThresholdsEnd { get; set; }
		public virtual int? Status { get; set; }

		public virtual long? OrganizationUnitId { get; set; }

        [ForeignKey("OrganizationUnitId")]
        public OrganizationUnit OrganizationUnitFk { get; set; }

		public virtual long? AssignedTo { get; set; }

		[ForeignKey("AssignedTo")]
		public User AssignedToFk { get; set; }

        public virtual int? KPICategoryId { get; set; }
        public virtual int? Direction { get; set; }
        public virtual int? Aggregated { get; set; }
        public virtual int? IsCalculatedTarget { get; set; }

        

        [ForeignKey("KPICategoryId")]
        public KPICategory KPICategoryFk { get; set; }

         public virtual List<KPIEntry> KPIEntries { get; set; }

        public virtual string Formula { get; set; }


    }
}