using GRC.InternalAudit;
using GRC.InternalAudit;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.InternalAudit
{
	[Table("AuditFindings")]
    public class AuditFinding : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual string Standard { get; set; }
		
		public virtual string Requirement { get; set; }
		
		public virtual string Finding { get; set; }
		
		public virtual string Evidence { get; set; }
		
		public virtual string FilePath { get; set; }
		
		public virtual int? Classification { get; set; }
		

		public virtual int? ChecklistQuestionId { get; set; }
		
        [ForeignKey("ChecklistQuestionId")]
		public ChecklistQuestion ChecklistQuestionFk { get; set; }
		
		public virtual int? InternalAuditScheduleId { get; set; }
		
        [ForeignKey("InternalAuditScheduleId")]
		public InternalAuditSchedule InternalAuditScheduleFk { get; set; }
		
    }
}