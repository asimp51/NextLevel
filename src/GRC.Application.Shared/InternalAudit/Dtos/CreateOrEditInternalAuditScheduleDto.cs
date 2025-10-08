
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GRC.InternalAudit.Dtos
{
    public class CreateOrEditInternalAuditScheduleDto : EntityDto<int?>
    {

		public int AuditTypeId { get; set; }
		
		
		[StringLength(InternalAuditScheduleConsts.MaxAuditLocationLength, MinimumLength = InternalAuditScheduleConsts.MinAuditLocationLength)]
		public string AuditLocation { get; set; }
		
		
		[StringLength(InternalAuditScheduleConsts.MaxAuditPurposeLength, MinimumLength = InternalAuditScheduleConsts.MinAuditPurposeLength)]
		public string AuditPurpose { get; set; }
		
		
		public int? CustomerId { get; set; }
		
					public string CustomerName { get; set; }

		public int? Status { get; set; }

		public DateTime? Date { get; set; }

		public string TentativeDate { get; set; }
		
		
		[StringLength(InternalAuditScheduleConsts.MaxOrganizationNameLength, MinimumLength = InternalAuditScheduleConsts.MinOrganizationNameLength)]
		public string OrganizationName { get; set; }
		
		
		public int? SupplierId { get; set; }
		public string SupplierName { get; set; }

		public virtual bool? IsCancel { get; set; }
		public virtual bool? IsFinish { get; set; }

		public virtual string CancelReason { get; set; }

		public virtual string AuditSummary { get; set; }

		public virtual string Confidentiality { get; set; }
		public virtual string Observation { get; set; }

		public virtual string Objective { get; set; }
		public List<long> MemberedOrganizationUnits { get; set; }
		public virtual string AuditCode { get; set; }
		public virtual string AutoCode { get; set; }

		public virtual int? Procedure { get; set; }
		public virtual int? Control { get; set; }
		public virtual int? Metrics { get; set; }
		public virtual int? Improvement { get; set; }
		public List<int> MemberedAuditCriteria { get; set; }
        public string OrganizationUnits { get; set; }

    }
}