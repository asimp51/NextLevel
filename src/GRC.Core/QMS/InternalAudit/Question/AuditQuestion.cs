using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.QMS.InternalAudit.Question
{
	[Table("AuditQuestions")]
    public class AuditQuestion : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }
			

		public virtual int? QuestionId { get; set; }
		
		public virtual int? FindingId { get; set; }
		
		public virtual string Description { get; set; }

        public virtual int? FileSize { get; set; }

        public virtual string ContentType { get; set; }

        public virtual string FileExtension { get; set; }

        public virtual string FileName { get; set; }

        public virtual string FilePath { get; set; }
        public virtual bool ReportFinding { get; set; }
		
		public virtual int? InternalAuditPlanChecklistId { get; set; }
		
		public virtual int? ChecklistSubClauseId { get; set; }

		public virtual int? OrganizationProessId { get; set; }
        public virtual string JsonData { get; set; }



    }
}