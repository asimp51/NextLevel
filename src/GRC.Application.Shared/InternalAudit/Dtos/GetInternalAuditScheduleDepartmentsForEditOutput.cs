using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.InternalAudit.Dtos
{
    public class GetInternalAuditScheduleDepartmentsForEditOutput
    {
		public CreateOrEditInternalAuditScheduleDepartmentsDto InternalAuditScheduleDepartments { get; set; }


    }
}