using Abp.Application.Services.Dto;
using System;

namespace GRC.InternalAudit.Dtos
{
    public class GetAllInternalAuditActivityAuditTeamsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public int? MaxInternalAuditActivityIdFilter { get; set; }
		public int? MinInternalAuditActivityIdFilter { get; set; }

		public long? MaxAuditTeamIdFilter { get; set; }
		public long? MinAuditTeamIdFilter { get; set; }



    }
}