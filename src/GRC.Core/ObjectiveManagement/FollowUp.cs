using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.ObjectiveManagement
{
	[Table("FollowUps")]
    public class FollowUp : CreationAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual int ObjectiveId { get; set; }
		
		public virtual string Comments { get; set; }
		
		public virtual string FilePath { get; set; }
		public virtual string FileExtension { get; set; }

		public virtual string FileName { get; set; }

		public virtual int? FileSize { get; set; }

		public virtual DateTime NextFollowUpDate { get; set; }
		
		public virtual long CommentedBy { get; set; }
		
		public virtual int Progress { get; set; }
		

    }
}