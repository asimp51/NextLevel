using GRC.DocumentControl;

using Abp.Organizations;
using GRC.Authorization.Users;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using Abp.Auditing;
using System.Collections.Generic;

namespace GRC.DocumentControl
{
	[Table("DocumentManagements")]
    [Audited]
    public class DocumentManagement : FullAuditedEntity , IMayHaveTenant, IMayHaveOrganizationUnit
	{
			public int? TenantId { get; set; }

        public int? LocationId { get; set; }
        public virtual string DocumentName { get; set; }
		public virtual string DocumentVersion { get; set; }

        public virtual string SignedBy { get; set; }
        public virtual string Tags { get; set; }

        [StringLength(DocumentManagementConsts.MaxDocumentFreeStyleLength, MinimumLength = DocumentManagementConsts.MinDocumentFreeStyleLength)]
		public virtual string DocumentFreeStyle { get; set; }
		
		public virtual string FilePath { get; set; }
		public virtual string FileExtension { get; set; }

		public virtual string FileName { get; set; }

		public virtual int? FileSize { get; set; }

		public virtual string RecordLocation { get; set; }
		
		public virtual DateTime? Retention { get; set; }
		
		public virtual int? MediaTypeId { get; set; }
		
		public virtual DateTime? EffectiveDate { get; set; }
		
		public virtual int? DocumentTemplateType { get; set; }
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public virtual string AutoCode { get; set; }
        public virtual string FolderPath { get; set; }
		public virtual string DocumentCode { get; set; }

		public virtual string Purpose { get; set; }
		public virtual string Scope { get; set; }
		public virtual string Statement { get; set; }

		public virtual string ProcessOwner { get; set; }
		public int? Progress { get; set; }


		public virtual int? DisposalMethodId { get; set; }
		
        [ForeignKey("DisposalMethodId")]
		public DisposalMethod DisposalMethodFk { get; set; }
		
		public virtual int? DocumentTypeId { get; set; }
		
        [ForeignKey("DocumentTypeId")]
		public DocumentType DocumentTypeFk { get; set; }
		
		public virtual int? DocumentCategoryId { get; set; }
		
        [ForeignKey("DocumentCategoryId")]
		public DocumentCategory DocumentCategoryFk { get; set; }
		
		public virtual long? OrganizationUnitId { get; set; }
		
        [ForeignKey("DepartmentId")]
		public OrganizationUnit OrganizationUnitFk { get; set; }
		public virtual DateTime? ApprovalDate { get; set; }
		public virtual DateTime? NextReviewDate { get; set; }


		public virtual long? Author { get; set; }

		[ForeignKey("Author")]
		public User AuthorFk { get; set; }
		public virtual bool? IsApproved { get; set; }

		public virtual long? Approver { get; set; }
		[ForeignKey("Approver")]
		public User ApproverFk { get; set; }

		public virtual List<DocumentChangeRight> DocumentChangeRights { get; set; }

		public virtual List<DocumentViewRight> DocumentViewRights { get; set; }

		public virtual List<DocumentManagementReviewer> DocumentManagementReviewers { get; set; }

	}
}