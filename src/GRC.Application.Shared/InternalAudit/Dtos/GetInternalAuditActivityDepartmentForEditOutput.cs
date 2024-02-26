using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.InternalAudit.Dtos
{
    public class GetInternalAuditActivityDepartmentForEditOutput
    {
        public CreateOrEditInternalAuditActivityDepartmentDto InternalAuditActivityDepartment { get; set; }

        public string OrganizationUnitDisplayName { get; set; }

        public string InternalAuditActivityDescription { get; set; }

    }
}