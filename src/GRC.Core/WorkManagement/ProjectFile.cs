using GRC.WorkManagement;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using System.Collections.Generic;

namespace GRC.WorkManagement
{
	[Table("ProjectFiles")]
    public class ProjectFile : FullAuditedEntity , IMayHaveTenant
    {
		public int? TenantId { get; set; }

		public virtual byte[] Bytes { get; set; }

		public virtual string ContentType { get; set; }

		public virtual string FileExtension { get; set; }

		public virtual string FileName { get; set; }
		public string MoveAfterName { get; set; }
		public bool ActiveFile { get; set; }
		public bool CurrentFile { get; set; }

		public virtual long FileSize { get; set; }
		public virtual String Tags { get; set; }
		public virtual String DocumentNo { get; set; }
		public virtual String DocumentName { get; set; }

		public virtual String Notes { get; set; }
		public virtual String OCRLanguage { get; set; }
		public virtual bool IsLock { get; set; }
		public virtual int? RetentionType { get; set; }
		public virtual int? FlowType { get; set; }
		public virtual bool MoveAfter { get; set; }
		public virtual int? MoveAfterId { get; set; }
		public virtual bool ShowMetadata { get; set; }
		public virtual bool ShowRelatedFile { get; set; }
		public virtual int? Version { get; set; }

		public virtual int? ParentId { get; set; }
		public virtual bool IsApproval { get; set; }
		public virtual bool IsApproved { get; set; }

		public virtual DateTime? RetentionDate { get; set; }
		public virtual int? RetentionMoveTo { get; set; }

		public virtual DateTime? DueDate { get; set; }
		public String Resolution { get; set; }

		public int? ResolutionStatus { get; set; }
		public virtual int? ModuleId { get; set; }

		public virtual int? RecordId { get; set; }
		[ForeignKey("ParentId")]
		public virtual ProjectFile Parent
		{
			get;
			set;
		}

		public virtual List<ProjectFileWorkflow> ProjectFileWorkflows { get; set; }


	}
}