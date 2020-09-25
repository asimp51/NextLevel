
using System;
using Abp.Application.Services.Dto;

namespace GRC.InternalAudit.Dtos
{
    public class InternalAuditPlanAuditorDto : EntityDto
    {
		public int InternalAuditPlanId { get; set; }

		public long AuditorId { get; set; }



    }
}