
using System;
using System.Collections.Generic;
using System.Web.Mvc;
using Abp.Application.Services.Dto;

namespace GRC.WorkManagement.Dtos
{
    public class ProjectFileDto : AuditedEntityDto
    {
			public  byte[] Bytes { get; set; }

		public  string ContentType { get; set; }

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

		public DateTime? RetentionDate { get; set; }
		public  int? RetentionMoveTo { get; set; }

		public  DateTime? DueDate { get; set; }
		public virtual int? ModuleId { get; set; }

		public virtual int? RecordId { get; set; }
		public virtual List<ProjectFileWorkflowDto> ProjectFileWorkflows { get; set; }
		public virtual List<ProjectFileDto> ProjectFiles { get; set; }
		

	}
}