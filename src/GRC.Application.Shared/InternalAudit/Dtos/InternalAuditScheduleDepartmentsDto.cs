
using System;
using Abp.Application.Services.Dto;

namespace GRC.InternalAudit.Dtos
{
    public class InternalAuditScheduleDepartmentsDto : EntityDto
    {
		public int InternalAuditScheduleId { get; set; }

		public long OrganizationUnitId { get; set; }



    }
}