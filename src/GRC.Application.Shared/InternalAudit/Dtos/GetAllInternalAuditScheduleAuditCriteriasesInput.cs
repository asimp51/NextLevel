using Abp.Application.Services.Dto;
using System;

namespace GRC.InternalAudit.Dtos
{
    public class GetAllInternalAuditScheduleAuditCriteriasesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public int? MaxLTAuditCriteriaIdFilter { get; set; }
		public int? MinLTAuditCriteriaIdFilter { get; set; }

		public int? MaxInternalAuditScheduleIdFilter { get; set; }
		public int? MinInternalAuditScheduleIdFilter { get; set; }



    }
}