using GRC.InternalAudit;
using GRC.InternalAudit;
using Abp.Organizations;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using GRC.LookUps;

namespace GRC.InternalAudit
{
	[Table("AuditFindings")]
    public class AuditFinding : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual int? Standard { get; set; }
		[ForeignKey("Standard")]
		public LTAuditCriteria LTAuditCriteriaFk { get; set; }

		public virtual string Requirement { get; set; }
        public virtual string NCStatement { get; set; }

        public virtual string Finding { get; set; }
		public virtual string StatusName { get; set; }
		public virtual int? Status { get; set; }

		public virtual string Evidence { get; set; }
		
		public virtual string FilePath { get; set; }
		public virtual string FileExtension { get; set; }
        public virtual string ContentType { get; set; }

        public virtual string FileName { get; set; }

		public virtual int? FileSize { get; set; }

		public virtual int? Classification { get; set; }
		
		public virtual int? InternalAuditPlanId { get; set; }
		

		public virtual int? ChecklistQuestionId { get; set; }
		
        [ForeignKey("ChecklistQuestionId")]
		public ChecklistQuestion ChecklistQuestionFk { get; set; }
		
		public virtual int? OrganizationProcessId { get; set; }
		
        [ForeignKey("OrganizationProcessId")]
		public OrganizationProcess OrganizationProcessFk { get; set; }
		
		public virtual long? OrganizationUnitId { get; set; }
		
        [ForeignKey("OrganizationUnitId")]
		public OrganizationUnit OrganizationUnitFk { get; set; }
		
    }
}