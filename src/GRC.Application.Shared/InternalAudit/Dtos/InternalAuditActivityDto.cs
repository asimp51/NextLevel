
using System;
using System.Collections.Generic;
using Abp.Application.Services.Dto;
using GRC.Authorization.Users.Dto;

namespace GRC.InternalAudit.Dtos
{
    public class InternalAuditActivityDto : EntityDto
    {
		public TimeSpan StartTime { get; set; }

		public TimeSpan EndTime { get; set; }

		public string Description { get; set; }

		public int InternalAuditPlanId { get; set; }
		public int? Department { get; set; }
		public string DepartmentName { get; set; }
		public List<string>  TeamName { get; set; }

		public List<UserListDto> TeamDetailName { get; set; }

		public DateTime DayDate { get; set; }
		public  bool? IsFinished { get; set; }

		public virtual List<InternalAuditActivityAuditorDto> InternalAuditActivityAuditors { get; set; }

		public virtual List<InternalAuditActivityAuditTeamDto> InternalAuditActivityAuditTeams { get; set; }

        public string AuditTeamName { get; set; }
   //     public InternalAuditActivityGroupedDto InternalAuditActivityPlan { get; set; }


    }
}