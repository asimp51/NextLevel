using Abp.Application.Services.Dto;
using System;

namespace GRC.InternalAudit.Dtos
{
    public class GetAllInternalAuditSchedulesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public int? MaxAuditTypeIdFilter { get; set; }
		public int? MinAuditTypeIdFilter { get; set; }

		public string AuditLocationFilter { get; set; }

		public string AuditPurposeFilter { get; set; }

		public int? MaxCustomerIdFilter { get; set; }
		public int? MinCustomerIdFilter { get; set; }

		public DateTime? MaxDateFilter { get; set; }
		public DateTime? MinDateFilter { get; set; }

		public string OrganizationNameFilter { get; set; }

		public int? MaxSupplierIdFilter { get; set; }
		public int? MinSupplierIdFilter { get; set; }

		/// <summary>
		/// Filter by archive status. If null, shows non-archived only. If true, shows archived only. If false, shows non-archived only.
		/// </summary>
		public bool? IsArchiveFilter { get; set; }

		/// <summary>
		/// Filter by audit schedule status (1=New, 2=InProgress, 3=OnHold, 4=Completed, 5=Cancelled, 6=Closed, 7=Rejected)
		/// </summary>
		public int? StatusFilter { get; set; }

    }
}