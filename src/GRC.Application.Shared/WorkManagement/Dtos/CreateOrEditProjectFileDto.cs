
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GRC.WorkManagement.Dtos
{
    public class CreateProjectFileDto : AuditedEntityDto<int?>
    {
        public virtual bool IsLastest { get; set; }

        public virtual string DocumentCode { get; set; }
		public virtual string Version { get; set; }

		public virtual DateTime? ApprovalDate { get; set; }
		public virtual DateTime? NextReviewDate { get; set; }
		public bool CurrentFile { get; set; }
		public bool ActiveFile { get; set; }

		public virtual string Purpose { get; set; }
		public virtual string Scope { get; set; }
		public virtual string Statement { get; set; }

		public virtual string ProcessOwner { get; set; }
		public int? Progress { get; set; }


		public virtual int? DisposalMethodId { get; set; }


		public virtual int? DocumentTypeId { get; set; }


		public virtual int? DocumentCategoryId { get; set; }

	
		public virtual int? DocumentTemplateType { get; set; }

		public virtual long? OrganizationUnitId { get; set; }

		public byte[] Bytes { get; set; }

		public long[] Approvers { get; set; }

		public string ContentType { get; set; }

		public string FileExtension { get; set; }

		public string FileName { get; set; }

		public long FileSize { get; set; }

		public String Tags { get; set; }
		public String DocumentNo { get; set; }
		public String Notes { get; set; }
		public String OCRLanguage { get; set; }
		public bool IsLock { get; set; }
		public bool IsApproval { get; set; }
		public bool IsApproved { get; set; }
		
		public String DocumentName { get; set; }

		public String Resolution { get; set; }

		public int? ResolutionStatus { get; set; }

		public int? RetentionType { get; set; }
		public int? FlowType { get; set; }
		public bool MoveAfter { get; set; }
		public int? MoveAfterId { get; set; }
		public int? ProjectId { get; set; }
        public String Hierarchy { get; set; }

        public virtual int? OldProjectId { get; set; }
        public string MoveAfterName { get; set; }

		public bool? ShowMetadata { get; set; }
		public int? ParentId { get; set; }

		public DateTime? RetentionDate { get; set; }
		public int? RetentionMoveTo { get; set; }

		public DateTime? DueDate { get; set; }
		public virtual int? ModuleId { get; set; }

		public virtual int? RecordId { get; set; }
		public virtual List<ProjectFileWorkflowDto> ProjectFileWorkflows { get; set; }

		// NEW: Custom Workflow Support (nullable for backward compatibility)
		public virtual int? WorkflowType { get; set; }  // 1=Approval, 2=Acknowledgement, 3=Review, 4=ESign
		public virtual WorkflowDefinitionDto WorkflowDefinition { get; set; }  // For custom workflows (FlowType=3)

	}

	public class EditProjectFileDto : EntityDto<int?>
	{

        public virtual string DocumentCode { get; set; }
        public virtual string Version { get; set; }
        public virtual DateTime? ApprovalDate { get; set; }
        public virtual DateTime? NextReviewDate { get; set; }
        public bool CurrentFile { get; set; }
        public bool ActiveFile { get; set; }

        public virtual string Purpose { get; set; }
        public virtual string Scope { get; set; }
        public virtual string Statement { get; set; }

        public virtual string ProcessOwner { get; set; }
        public int? Progress { get; set; }


        public virtual int? DisposalMethodId { get; set; }


        public virtual int? DocumentTypeId { get; set; }


        public virtual int? DocumentCategoryId { get; set; }


        public virtual int? DocumentTemplateType { get; set; }

        public virtual long? OrganizationUnitId { get; set; }


        public long[] Approvers { get; set; }





        public String Tags { get; set; }
        public String DocumentNo { get; set; }
        public String Notes { get; set; }
        public String OCRLanguage { get; set; }
        public bool IsLock { get; set; }
        public bool IsApproval { get; set; }
        public bool IsApproved { get; set; }

        public String DocumentName { get; set; }

        public String Resolution { get; set; }

        public int? ResolutionStatus { get; set; }

        public int? RetentionType { get; set; }
        public int? FlowType { get; set; }
        public bool MoveAfter { get; set; }
        public int? MoveAfterId { get; set; }
        public int? ProjectId { get; set; }
        public String Hierarchy { get; set; }

        public virtual int? OldProjectId { get; set; }
        public string MoveAfterName { get; set; }

        public bool? ShowMetadata { get; set; }
        public int? ParentId { get; set; }

        public DateTime? RetentionDate { get; set; }
        public int? RetentionMoveTo { get; set; }

        public DateTime? DueDate { get; set; }
        public virtual int? ModuleId { get; set; }

        public virtual int? RecordId { get; set; }
        public virtual List<ProjectFileWorkflowDto> ProjectFileWorkflows { get; set; }

        // NEW: Custom Workflow Support (nullable for backward compatibility)
        public virtual int? WorkflowType { get; set; }  // 1=Approval, 2=Acknowledgement, 3=Review, 4=ESign
        public virtual WorkflowDefinitionDto WorkflowDefinition { get; set; }  // For custom workflows (FlowType=3)

    }


    public class UpdateProjectFileDto : EntityDto<int?>
    {

        public virtual string DocumentCode { get; set; }
        public virtual string Version { get; set; }
        public virtual DateTime? ApprovalDate { get; set; }
        public virtual DateTime? NextReviewDate { get; set; }
        public bool CurrentFile { get; set; }
        public bool ActiveFile { get; set; }

        public virtual string Purpose { get; set; }
        public virtual string Scope { get; set; }
        public virtual string Statement { get; set; }

        public virtual string ProcessOwner { get; set; }
        public int? Progress { get; set; }


        public virtual int? DisposalMethodId { get; set; }


        public virtual int? DocumentTypeId { get; set; }


        public virtual int? DocumentCategoryId { get; set; }


        public virtual int? DocumentTemplateType { get; set; }

        public virtual long? OrganizationUnitId { get; set; }


        public long[] Approvers { get; set; }





        public String Tags { get; set; }
        public String DocumentNo { get; set; }
        public String Notes { get; set; }
        public String OCRLanguage { get; set; }
        public bool IsLock { get; set; }
        public bool IsApproval { get; set; }
        public bool IsApproved { get; set; }

        public String DocumentName { get; set; }

        public String Resolution { get; set; }

        public int? ResolutionStatus { get; set; }

        public int? RetentionType { get; set; }
        public int? FlowType { get; set; }
        public bool MoveAfter { get; set; }
        public int? MoveAfterId { get; set; }
        public int? ProjectId { get; set; }
        public String Hierarchy { get; set; }

        public virtual int? OldProjectId { get; set; }
        public string MoveAfterName { get; set; }

        public bool? ShowMetadata { get; set; }
        public int? ParentId { get; set; }

        public DateTime? RetentionDate { get; set; }
        public int? RetentionMoveTo { get; set; }

        public DateTime? DueDate { get; set; }
        public virtual int? ModuleId { get; set; }

        public virtual int? RecordId { get; set; }
        public virtual List<ProjectFileWorkflowDto> ProjectFileWorkflows { get; set; }

        // NEW: Custom Workflow Support (nullable for backward compatibility)
        public virtual int? WorkflowType { get; set; }  // 1=Approval, 2=Acknowledgement, 3=Review, 4=ESign
        public virtual WorkflowDefinitionDto WorkflowDefinition { get; set; }  // For custom workflows (FlowType=3)

    }


    public class RetentionProjectFileDto : EntityDto<int?>
	{



		
		public bool RetentionType { get; set; }
		
		public DateTime? RetentionDate { get; set; }
		public int? RetentionMoveTo { get; set; }

		

	}

    public class QuizProjectFileDto : EntityDto<int?>
    {

        public string QuizFile { get; set; }


    }
    public class CurrentProjectFileDto : EntityDto<int?>
    {

        public bool CurrentFile { get; set; }


    }


    public class ApprovalDetails : EntityDto<int?>
    {




        public string Message { get; set; }

        public long? UserId { get; set; }



    }


    public class CreateOrEditProjectFileDto : EntityDto<int?>
    {


        public virtual string DocumentCode { get; set; }
        public virtual string Version { get; set; }
        public virtual DateTime? ApprovalDate { get; set; }
        public virtual DateTime? NextReviewDate { get; set; }
        public bool CurrentFile { get; set; }
        public bool ActiveFile { get; set; }

        public virtual string Purpose { get; set; }
        public virtual string Scope { get; set; }
        public virtual string Statement { get; set; }

        public virtual string ProcessOwner { get; set; }
        public int? Progress { get; set; }


        public virtual int? DisposalMethodId { get; set; }


        public virtual int? DocumentTypeId { get; set; }


        public virtual int? DocumentCategoryId { get; set; }


        public virtual int? DocumentTemplateType { get; set; }

        public virtual long? OrganizationUnitId { get; set; }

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

        public String DocumentName { get; set; }

        public String Resolution { get; set; }

        public int? ResolutionStatus { get; set; }

        public int? RetentionType { get; set; }
        public int? FlowType { get; set; }
        public bool MoveAfter { get; set; }
        public int? MoveAfterId { get; set; }
        public int? ProjectId { get; set; }

        public string MoveAfterName { get; set; }

        public bool? ShowMetadata { get; set; }
        public int? ParentId { get; set; }

        public DateTime? RetentionDate { get; set; }
        public int? RetentionMoveTo { get; set; }

        public DateTime? DueDate { get; set; }
        public virtual int? ModuleId { get; set; }

        public virtual int? RecordId { get; set; }
        public virtual List<ProjectFileWorkflowDto> ProjectFileWorkflows { get; set; }

        // NEW: Custom Workflow Support (nullable for backward compatibility)
        public virtual int? WorkflowType { get; set; }  // 1=Approval, 2=Acknowledgement, 3=Review, 4=ESign
        public virtual WorkflowDefinitionDto WorkflowDefinition { get; set; }  // For custom workflows (FlowType=3)

    }


}