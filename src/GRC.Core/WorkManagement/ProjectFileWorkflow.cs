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

	}
}