using GRC.Authorization.Users;
using GRC.WorkManagement;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using Abp.Auditing;

namespace GRC.WorkManagement
{
	[Table("ProjectFileWorkflows")]
    [Audited]
    public class ProjectFileWorkflow : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }

        public virtual string Description { get; set; }

        public virtual string Comment { get; set; }
		
		public virtual int? Status { get; set; }
		

		public virtual long? UserId { get; set; }
		
        [ForeignKey("UserId")]
		public User UserFk { get; set; }
		
		public virtual int? ProjectFileId { get; set; }
        public virtual int? Usability { get; set; }
        public virtual int? Practicality { get; set; }
        public virtual int? Purpose { get; set; }


        [ForeignKey("ProjectFileId")]
		public ProjectFile ProjectFileFk { get; set; }
		public byte[] Bytes { get; set; }

		public string ContentType { get; set; }

		public string FileExtension { get; set; }
        public virtual string FilePath { get; set; }

        public string FileName { get; set; }

		public  long? FileSize { get; set; }
		public  bool ActivateFlow { get; set; }

        // NEW FIELDS for Custom Workflow Support (All nullable for backward compatibility)
        public virtual int? StageNumber { get; set; }           // Stage in custom workflow (1, 2, 3, etc.)
        public virtual string StageName { get; set; }           // "Department Approval", "Management Review"
        public virtual int? StepOrder { get; set; }             // Order within stage for serial steps
        public virtual bool IsParallelStep { get; set; }        // True if parallel with others in same stage
        public virtual int? WorkflowStepType { get; set; }      // 1=Approval, 2=Acknowledgement, 3=Review, 4=ESign
        public virtual DateTime? AcknowledgedDate { get; set; } // For acknowledgement workflows
        public virtual DateTime? ReviewedDate { get; set; }     // For review workflows
        public virtual DateTime? SignedDate { get; set; }       // For eSign workflows
        public virtual string SignatureData { get; set; }       // Base64 signature image
        public virtual bool IsAcknowledged { get; set; }        // Acknowledgement flag
        public virtual bool IsReviewed { get; set; }            // Review completed flag
        public virtual bool IsSigned { get; set; }              // Signature completed flag

	}
}