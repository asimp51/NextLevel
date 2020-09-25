
using System;
using Abp.Application.Services.Dto;

namespace GRC.InternalAudit.Dtos
{
    public class InternalAuditPlanDto : EntityDto
    {
		public int InternalAuditScheduleId { get; set; }

		public DateTime StartDate { get; set; }

		public DateTime EndDate { get; set; }



    }
}