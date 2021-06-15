using GRC.Improvement;
using GRC.LookUps;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.Improvement
{
	[Table("ProjectGoals")]
    public class ProjectGoal : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			


		public virtual int? ImprovementProjectId { get; set; }
		
        [ForeignKey("ImprovementProjectId")]
		public ImprovementProject ImprovementProjectFk { get; set; }
		
		public virtual int? GoalId { get; set; }
		
        [ForeignKey("GoalId")]
		public Goal GoalFk { get; set; }
		
    }
}