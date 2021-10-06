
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

		public int? Status { get; set; }

		public string AuditLocation { get; set; }

		public string AuditPurpose { get; set; }

		public int? CustomerId { get; set; }

		public DateTime Date { get; set; }

		public string OrganizationName { get; set; }

		public int? SupplierId { get; set; }

		public virtual bool? IsCancel { get; set; }
		public virtual string CancelReason { get; set; }

	

	}
}