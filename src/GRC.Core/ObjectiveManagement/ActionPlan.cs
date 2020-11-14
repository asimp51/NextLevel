using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.ObjectiveManagement
{
	[Table("ActionPlans")]
    public class ActionPlan : CreationAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual int ObjectiveId { get; set; }
		
		public virtual string PlanDescription { get; set; }
		
		public virtual DateTime TargetDate { get; set; }
		
		public virtual string RequiredResource { get; set; }
		
		public virtual string EvaluationMethod { get; set; }
		

    }
}