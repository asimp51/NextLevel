using Abp.Application.Services.Dto;
using System;

namespace GRC.InternalAudit.Dtos
{
    public class GetAllInternalAuditScheduleDepartmentsesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public int? MaxInternalAuditScheduleIdFilter { get; set; }
		public int? MinInternalAuditScheduleIdFilter { get; set; }

		public long? MaxOrganizationUnitIdFilter { get; set; }
		public long? MinOrganizationUnitIdFilter { get; set; }



    }
}