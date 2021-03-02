using Abp.Application.Services.Dto;
using System;

namespace GRC.QMS.App.InternalAudit.Dtos
{
    public class GetAllInternalAuditPlanChecklistsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public int? MaxInternalAuditPlanIdFilter { get; set; }
		public int? MinInternalAuditPlanIdFilter { get; set; }

		public int? MaxChecklistIdFilter { get; set; }
		public int? MinChecklistIdFilter { get; set; }



    }
}