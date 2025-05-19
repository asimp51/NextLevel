using GRC.WorkManagement;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using System.Collections.Generic;
using GRC.DocumentControl;
using Abp.Organizations;

namespace GRC.WorkManagement
{
	[Table("ProjectFiles")]
    public class ProjectFile : FullAuditedEntity , IMayHaveTenant, IMayHaveOrganizationUnit
	{
		public int? TenantId { get; set; }
        public int? LocationId { get; set; }
        public virtual string DocumentCode { get; set; }
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public virtual string AutoCode { get; set; }

        public virtual string Purpose { get; set; }
		public virtual string Scope { get; set; }
		public virtual string Statement { get; set; }

		public virtual string ProcessOwner { get; set; }
		public int? Progress { get; set; }

        public  string Quiz { get; set; }

        public virtual int? DisposalMethodId { get; set; }

		[ForeignKey("DisposalMethodId")]
		public DisposalMethod DisposalMethodFk { get; set; }

		public virtual int? DocumentTypeId { get; set; }

		[ForeignKey("DocumentTypeId")]
		public DocumentType DocumentTypeFk { get; set; }

		public virtual int? DocumentCategoryId { get; set; }

		[ForeignKey("DocumentCategoryId")]
		public DocumentCategory DocumentCategoryFk { get; set; }
		public virtual int? DocumentTemplateType { get; set; }

		public virtual long? OrganizationUnitId { get; set; }

		[ForeignKey("OrganizationUnitId")]
		public OrganizationUnit OrganizationUnitFk { get; set; }

		public virtual DateTime? ApprovalDate { get; set; }
		public virtual DateTime? NextReviewDate { get; set; }
		public virtual byte[] Bytes { get; set; }

		public virtual string ContentType { get; set; }
        public virtual string FilePath { get; set; }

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
		public virtual string Version { get; set; }

		public virtual int? ParentId { get; set; }
		public virtual bool IsApproval { get; set; }
		public virtual bool IsApproved { get; set; }

		public virtual DateTime? RetentionDate { get; set; }
		public virtual int? RetentionMoveTo { get; set; }

		public virtual DateTime? DueDate { get; set; }
		public String Resolution { get; set; }
        public String Hierarchy { get; set; }

        public int? ResolutionStatus { get; set; }
		public virtual int? ModuleId { get; set; }
		public virtual int? ProjectId { get; set; }
        public virtual int? OldProjectId { get; set; }

        [ForeignKey("ProjectId")]
		public Project ProjectFk { get; set; }
		public virtual int? RecordId { get; set; }
		[ForeignKey("ParentId")]
		public virtual ProjectFile Parent
		{
			get;
			set;
		}

		public virtual List<ProjectFileWorkflow> ProjectFileWorkflows { get; set; }


	}


    public class Selected 
    {
        public List<long?> SelectedIds { get; set; }

     
    }

}