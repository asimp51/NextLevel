using Abp.Application.Services.Dto;
using System;

namespace GRC.InternalAudit.Dtos
{
    public class GetAllInternalAuditActivityDepartmentsInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string OrganizationUnitDisplayNameFilter { get; set; }

        public string InternalAuditActivityDescriptionFilter { get; set; }

    }
}