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



    }
}