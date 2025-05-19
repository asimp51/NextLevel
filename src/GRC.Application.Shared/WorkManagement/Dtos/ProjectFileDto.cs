
using System;
using System.Collections.Generic;
using Abp.Application.Services.Dto;

namespace GRC.WorkManagement.Dtos
{
    public class ProjectFileDto : AuditedEntityDto
    {
			public  byte[] Bytes { get; set; }
        //     Creation date of this entity.
        public string Quiz { get; set; }


        public string ContentType { get; set; }

		public  string FileExtension { get; set; }

		public  string FileName { get; set; }

		public  long FileSize { get; set; }

		public  String Tags { get; set; }
		public  String DocumentNo { get; set; }
		public virtual String DocumentName { get; set; }

		public String Notes { get; set; }
		public  String OCRLanguage { get; set; }
		public  bool IsLock { get; set; }
		public bool IsApproval { get; set; }
		public bool IsApproved{ get; set; }

		public String Resolution { get; set; }
        public  string AutoCode { get; set; }

        public int? ResolutionStatus { get; set; }

		public virtual int? RetentionType { get; set; }
		public int? FlowType { get; set; }
		public  bool MoveAfter { get; set; }
		public bool ActiveFile { get; set; }
		public bool CurrentFile{ get; set; }

		public int? MoveAfterId { get; set; }
		public  string MoveAfterName { get; set; }

		public bool? ShowMetadata { get; set; }
		public  int? ParentId { get; set; }
		public int? ProjectId { get; set; }
        public int? OldProjectId { get; set; }
        public String Hierarchy { get; set; }

        public DateTime? RetentionDate { get; set; }
		public  int? RetentionMoveTo { get; set; }

		public  DateTime? DueDate { get; set; }
		public virtual int? ModuleId { get; set; }

		public virtual int? RecordId { get; set; }
		public virtual List<ProjectFileWorkflowDto> ProjectFileWorkflows { get; set; }
		public virtual List<ProjectFileDto> ProjectFiles { get; set; }

		public virtual string Purpose { get; set; }
		public virtual string Scope { get; set; }
		public virtual string Statement { get; set; }

		public virtual string ProcessOwner { get; set; }
		public int? Progress { get; set; }
		public virtual long? OrganizationUnitId { get; set; }
		public virtual DateTime? ApprovalDate { get; set; }
		public virtual DateTime? NextReviewDate { get; set; }
		public virtual int? DisposalMethodId { get; set; }

		public virtual int DocumentTemplateType { get; set; }

		public virtual string DocumentCode { get; set; }

		public virtual int? DocumentTypeId { get; set; }

		public virtual string Version { get; set; }


		public virtual int? DocumentCategoryId { get; set; }

	}
}