using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.InternalAudit.Dtos
{
    public class CreateOrEditInternalAuditActivityDepartmentDto : EntityDto<int?>
    {

        public long? OrganizationUnitId { get; set; }

        public int? InternalAuditActivityId { get; set; }

    }
}