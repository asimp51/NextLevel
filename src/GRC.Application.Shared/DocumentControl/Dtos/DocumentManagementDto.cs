
using System;
using Abp.Application.Services.Dto;

namespace GRC.DocumentControl.Dtos
{
    public class DocumentManagementDto : AuditedEntityDto
    {
		public virtual string DocumentName { get; set; }
		public virtual string DocumentCode { get; set; }
		public virtual string DocumentNo { get; set; }
        public virtual int? RecordId { get; set; }
        public virtual int? ModuleId { get; set; }

        public virtual int? ParentId { get; set; }

        public virtual string DocumentVersion { get; set; }
		public virtual DateTime? EffectiveDate { get; set; }

		public string DocumentFreeStyle { get; set; }

		public string FilePath { get; set; }

		public string RecordLocation { get; set; }

		public virtual DateTime? Retention { get; set; }

		public virtual int? MediaTypeId { get; set; }

		public int? Progress { get; set; }

		public int? DisposalMethodId { get; set; }

		 		 public int? DocumentTypeId { get; set; }

		 		 public int? DocumentCategoryId { get; set; }

		 		 public long? DepartmentId { get; set; }

		 		 public long? Author { get; set; }
        public int? ResolutionStatus { get; set; }

        public long? Approver { get; set; }
		public virtual bool? IsApproved { get; set; }
		public virtual DateTime? ApprovalDate { get; set; }

        public virtual DateTime? DueDate { get; set; }
    }
}