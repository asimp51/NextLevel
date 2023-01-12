
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GRC.WorkManagement.Dtos
{
    public class CreateProjectFileDto : EntityDto<int?>
    {

		public byte[] Bytes { get; set; }

		public long[] Approvers { get; set; }

		public string ContentType { get; set; }

		public string FileExtension { get; set; }

		public string FileName { get; set; }

		public string FileSize { get; set; }

		public String Tags { get; set; }
		public String DocumentNo { get; set; }
		public String Notes { get; set; }
		public String OCRLanguage { get; set; }
		public bool IsLock { get; set; }
		public bool IsApproval { get; set; }
		public bool IsApproved { get; set; }

		public String Resolution { get; set; }

		public int? ResolutionStatus { get; set; }

		public int? RetentionType { get; set; }
		public int? FlowType { get; set; }
		public bool MoveAfter { get; set; }
		public int? MoveAfterId { get; set; }
		public string MoveAfterName { get; set; }

		public bool? ShowMetadata { get; set; }
		public int? ParentId { get; set; }

		public DateTime? RetentionDate { get; set; }
		public int? RetentionMoveTo { get; set; }

		public DateTime? DueDate { get; set; }
		public virtual int? ModuleId { get; set; }

		public virtual int? RecordId { get; set; }
		public virtual List<ProjectFileWorkflowDto> ProjectFileWorkflows { get; set; }


	}

	public class EditProjectFileDto : EntityDto<int?>
	{

		public long[] Approvers { get; set; }


		public String Tags { get; set; }
		public String DocumentNo { get; set; }
		public String Notes { get; set; }
		public String OCRLanguage { get; set; }
		public bool IsLock { get; set; }
		public bool IsApproval { get; set; }
		public bool IsApproved { get; set; }

		public String Resolution { get; set; }

		public int? ResolutionStatus { get; set; }

		public int? RetentionType { get; set; }
		public int? FlowType { get; set; }
		public bool MoveAfter { get; set; }
		public int? MoveAfterId { get; set; }
		public string MoveAfterName { get; set; }

		public bool? ShowMetadata { get; set; }
		public int? ParentId { get; set; }

		public DateTime? RetentionDate { get; set; }
		public int? RetentionMoveTo { get; set; }

		public DateTime? DueDate { get; set; }
		public virtual int? ModuleId { get; set; }

		public virtual int? RecordId { get; set; }

		public virtual List<ProjectFileWorkflowDto> ProjectFileWorkflows { get; set; }

	}


	public class RetentionProjectFileDto : EntityDto<int?>
	{



		
		public bool RetentionType { get; set; }
		
		public DateTime? RetentionDate { get; set; }
		public int? RetentionMoveTo { get; set; }

		

	}

}