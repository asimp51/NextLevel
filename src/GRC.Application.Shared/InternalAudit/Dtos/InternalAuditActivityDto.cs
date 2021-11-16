
using System;
using System.Collections.Generic;
using Abp.Application.Services.Dto;

namespace GRC.InternalAudit.Dtos
{
    public class InternalAuditActivityDto : EntityDto
    {
		public TimeSpan StartTime { get; set; }

		public TimeSpan EndTime { get; set; }

		public string Description { get; set; }

		public int InternalAuditPlanId { get; set; }

		public DateTime DayDate { get; set; }
		public  bool? IsFinished { get; set; }

		public virtual List<InternalAuditActivityAuditorDto> InternalAuditActivityAuditors { get; set; }

		public virtual List<InternalAuditActivityAuditTeamDto> InternalAuditActivityAuditTeams { get; set; }
	}
}