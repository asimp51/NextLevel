using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using System.Collections.Generic;

namespace GRC.InternalAudit
{
	[Table("InternalAuditPlans")]
    public class InternalAuditPlan : FullAuditedEntity , IMayHaveTenant 
    {

		public int? TenantId { get; set; }
        public virtual int InternalAuditScheduleId { get; set; }
		
		public virtual DateTime StartDate { get; set; }
		public virtual DateTime? NotificationDate { get; set; }

		public int ManDays { get; set; }

		public virtual DateTime EndDate { get; set; }
		public int? TotalActivities { get; set; }

		public int? Progress { get; set; }

		public virtual List<InternalAuditActivity> InternalAuditActivities { get; set; }
		public virtual List<InternalAuditPlanAuditor> InternalAuditPlanAuditors { get; set; }

		public virtual List<InternalAuditPlanAuditTeam> InternalAuditPlanAuditTeams { get; set; }

	}
}