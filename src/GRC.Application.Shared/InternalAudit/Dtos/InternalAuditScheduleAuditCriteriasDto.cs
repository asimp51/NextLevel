
using System;
using Abp.Application.Services.Dto;

namespace GRC.InternalAudit.Dtos
{
    public class InternalAuditScheduleAuditCriteriasDto : EntityDto
    {
		public int LTAuditCriteriaId { get; set; }

		public int InternalAuditScheduleId { get; set; }



    }
}