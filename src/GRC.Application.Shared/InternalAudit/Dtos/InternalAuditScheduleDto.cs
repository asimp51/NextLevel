
using System;
using System.Collections.Generic;
using System.Web.Mvc;
using Abp.Application.Services.Dto;

namespace GRC.InternalAudit.Dtos
{
    public class InternalAuditScheduleDto : EntityDto
    {
		public int AuditTypeId { get; set; }
		public string AuditType { get; set; }
		public bool? isAuditor { get; set; }

		public int? Status { get; set; }

		public string AuditLocation { get; set; }

		public string AuditPurpose { get; set; }

		public int? CustomerId { get; set; }
		public string CustomerName { get; set; }

		public DateTime Date { get; set; }

		public string OrganizationName { get; set; }

		public int? SupplierId { get; set; }
		public string SupplierName { get; set; }

		public virtual int? Procedure { get; set; }
		public virtual int? Control { get; set; }
		public virtual int? Metrics { get; set; }
		public virtual int? Improvement { get; set; }

		public virtual bool? IsCancel { get; set; }
		public virtual bool? IsFinish { get; set; }
		public virtual string Signature { get; set; }

		public virtual string CancelReason { get; set; }

		public virtual string AuditSummary { get; set; }

		public virtual string Confidentiality { get; set; }
		public virtual string Observation { get; set; }

		public virtual string Objective { get; set; }
		public virtual string AuditCode { get; set; }

	}
}