using Abp.Application.Services.Dto;
using System;

namespace GRC.InternalAudit.Dtos
{
    public class GetAllInternalAuditActivitiesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public DateTime? MaxStartTimeFilter { get; set; }
		public DateTime? MinStartTimeFilter { get; set; }

		public DateTime? MaxEndTimeFilter { get; set; }
		public DateTime? MinEndTimeFilter { get; set; }

		public string DescriptionFilter { get; set; }

		public int? MaxInternalAuditPlanIdFilter { get; set; }
		public int? MinInternalAuditPlanIdFilter { get; set; }
		public int? InternalAuditPlanIdFilter { get; set; }



	}
}