using System;
using Abp.Application.Services.Dto;

namespace GRC.InternalAudit.Dtos
{
    public class InternalAuditActivityDepartmentDto : EntityDto
    {

        public long? OrganizationUnitId { get; set; }

        public int? InternalAuditActivityId { get; set; }

    }
}