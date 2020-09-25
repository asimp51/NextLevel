
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.InternalAudit.Dtos
{
    public class CreateOrEditInternalAuditScheduleDepartmentsDto : EntityDto<int?>
    {

		public int InternalAuditScheduleId { get; set; }
		
		
		public long OrganizationUnitId { get; set; }
		
		

    }
}