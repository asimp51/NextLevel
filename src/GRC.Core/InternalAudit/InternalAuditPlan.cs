using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.InternalAudit
{
	[Table("InternalAuditPlans")]
    public class InternalAuditPlan : FullAuditedEntity , IMayHaveTenant 
    {

		public int? TenantId { get; set; }

		public virtual int InternalAuditScheduleId { get; set; }
		
		public virtual DateTime StartDate { get; set; }
		public int ManDays { get; set; }

		public virtual DateTime EndDate { get; set; }
		public int? TotalActivities { get; set; }

		public int? Progress { get; set; }

	}
}