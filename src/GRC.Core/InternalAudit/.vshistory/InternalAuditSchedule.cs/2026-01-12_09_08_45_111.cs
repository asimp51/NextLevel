using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using System.Collections.Generic;

namespace GRC.InternalAudit
{
	[Table("InternalAuditSchedules")]
    public class InternalAuditSchedule : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }

        public int? LocationId { get; set; }
        public virtual int AuditTypeId { get; set; }
		
		[StringLength(InternalAuditScheduleConsts.MaxAuditLocationLength, MinimumLength = InternalAuditScheduleConsts.MinAuditLocationLength)]
		public virtual string AuditLocation { get; set; }
		
		[StringLength(InternalAuditScheduleConsts.MaxAuditPurposeLength, MinimumLength = InternalAuditScheduleConsts.MinAuditPurposeLength)]
		public virtual string AuditPurpose { get; set; }
		
		public virtual int? CustomerId { get; set; }
		public virtual string CustomerName { get; set; }

		public virtual int? Status { get; set; }
		public virtual string StatusName { get; set; }
		public virtual string FilePath { get; set; }

		public virtual string FileExtension { get; set; }

		public virtual string FileName { get; set; }

		public virtual int? FileSize { get; set; }
		public virtual int? Procedure { get; set; }
		public virtual int? Control { get; set; }
		public virtual int? Metrics { get; set; }
		public virtual int? Improvement { get; set; }


		public virtual DateTime Date { get; set; }
        public virtual string TentativeDate { get; set; }

        public virtual string OrganizationName { get; set; }
		
		public virtual int? SupplierId { get; set; }
		public virtual string SupplierName { get; set; }

		public virtual bool? IsCancel { get; set; }
        public virtual bool IsArcheive { get; set; }

        public virtual bool? IsFinish { get; set; }

		public virtual string CancelReason { get; set; }
     //   [NotMapped]
        public InternalAuditPlan  InternalAuditPlans { get; set; }

        
        public virtual string AuditSummary { get; set; }

		public virtual string Confidentiality { get; set; }
		public virtual string Observation { get; set; }

		public virtual string Objective { get; set; }
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public virtual string AutoCode { get; set; }

    }
}