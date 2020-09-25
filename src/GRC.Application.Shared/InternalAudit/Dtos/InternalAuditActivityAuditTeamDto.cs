
using System;
using Abp.Application.Services.Dto;

namespace GRC.InternalAudit.Dtos
{
    public class InternalAuditActivityAuditTeamDto : EntityDto
    {
		public int InternalAuditActivityId { get; set; }

		public long AuditTeamId { get; set; }



    }
}