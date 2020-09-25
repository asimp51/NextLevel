
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.InternalAudit.Dtos
{
    public class CreateOrEditInternalAuditScheduleAuditCriteriasDto : EntityDto<int?>
    {

		public int LTAuditCriteriaId { get; set; }
		
		
		public int InternalAuditScheduleId { get; set; }
		
		

    }
}