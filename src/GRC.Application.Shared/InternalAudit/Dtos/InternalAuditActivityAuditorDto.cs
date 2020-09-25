
using System;
using Abp.Application.Services.Dto;

namespace GRC.InternalAudit.Dtos
{
    public class InternalAuditActivityAuditorDto : EntityDto
    {
		public int InternalAuditActivityId { get; set; }

		public long AuditorId { get; set; }



    }
}