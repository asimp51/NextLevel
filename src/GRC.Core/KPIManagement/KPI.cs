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
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public virtual string AutoCode { get; set; }

        [Required]
        public virtual string KPIName { get; set; }
        public virtual string UserList { get; set; }

        public virtual string Description { get; set; }

        public virtual int? Frequency { get; set; }  // 1=Daily, 2=Weekly, etc.  
        public virtual int? Perspective { get; set; }

        public virtual int? Metric { get; set; }
		public virtual string MetricName { get; set; }
		public string AssignedTos { get; set; }

		public virtual int Visualization { get; set; }

        public virtual decimal? StartValue { get; set; }

        public virtual decimal? TargetValue { get; set; }

        public virtual decimal? RAG01 { get; set; }

        public virtual decimal? RAG02 { get; set; }
        public virtual decimal? RAG03 { get; set; }
		public virtual string WorkingDays { get; set; }

		public virtual decimal? RAG04 { get; set; }
        public virtual int? Status { get; set; }

		public virtual long? OrganizationUnitId { get; set; }

        [ForeignKey("OrganizationUnitId")]
        public OrganizationUnit OrganizationUnitFk { get; set; }

		public virtual long? AssignedTo { get; set; }

		[ForeignKey("AssignedTo")]
		public User AssignedToFk { get; set; }

        public virtual int? KPICategoryId { get; set; }
        public virtual int? Direction { get; set; }  // 1=Up, 2=Down 
        public virtual int? Aggregated { get; set; } // 1=Sum, 2=Avg, 3=Last 
        public virtual int? CalculatedBy { get; set; }
        public virtual bool IsCalculatedTarget { get; set; }


        public int? LocationId { get; set; }

        [ForeignKey("KPICategoryId")]
        public KPICategory KPICategoryFk { get; set; }

         public virtual List<KPIEntry> KPIEntries { get; set; }

        public virtual string Formula { get; set; }


    }
}