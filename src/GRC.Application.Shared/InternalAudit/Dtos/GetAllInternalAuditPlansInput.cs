using Abp.Application.Services.Dto;
using System;

namespace GRC.InternalAudit.Dtos
{
    public class GetAllInternalAuditPlansInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public int? MaxInternalAuditScheduleIdFilter { get; set; }
		public int? MinInternalAuditScheduleIdFilter { get; set; }

		public DateTime? MaxStartDateFilter { get; set; }
		public DateTime? MinStartDateFilter { get; set; }

		public DateTime? MaxEndDateFilter { get; set; }
		public DateTime? MinEndDateFilter { get; set; }



    }
}