using Abp.Application.Services.Dto;
using System;

namespace GRC.InternalAudit.Dtos
{
    public class GetAllInternalAuditPlanAuditTeamsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public int? MaxInternalAuditPlanIdFilter { get; set; }
		public int? MinInternalAuditPlanIdFilter { get; set; }

		public long? MaxAuditTeamIdFilter { get; set; }
		public long? MinAuditTeamIdFilter { get; set; }



    }
}