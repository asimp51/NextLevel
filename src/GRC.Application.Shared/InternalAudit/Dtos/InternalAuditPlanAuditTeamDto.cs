
using System;
using Abp.Application.Services.Dto;

namespace GRC.InternalAudit.Dtos
{
    public class InternalAuditPlanAuditTeamDto : EntityDto
    {
		public int InternalAuditPlanId { get; set; }

		public long AuditTeamId { get; set; }



    }
}