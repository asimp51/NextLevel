using GRC.Authorization.Users;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using Abp.Auditing;

namespace GRC.MRM
{
	[Table("AgendaTasks")]
    [Audited]
    public class AgendaTask : Entity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual string TaskDetail { get; set; }
		
		public virtual DateTime TargetDate { get; set; }
		
		public virtual int TaskStatus { get; set; }
		
		public virtual int TaskPriority { get; set; }
		
		public virtual string FilePath { get; set; }

		public virtual string FileExtension { get; set; }

		public virtual string FileName { get; set; }

		public virtual int? FileSize { get; set; }
		public virtual string TaskTitle { get; set; }

		public virtual string Color { get; set; }

		public virtual int ModuleId { get; set; }
		
		public virtual int Progress { get; set; }
		
		public virtual int MasterRecordId { get; set; }
		
		public virtual string Score { get; set; }
		
		public virtual int ResultType { get; set; }
		
		public virtual string ResultTypeName { get; set; }
		
		public virtual string StartValue { get; set; }
		
		public virtual string TargetValue { get; set; }
		

		public virtual long? AssignedTo { get; set; }
		
        [ForeignKey("AssignedTo")]
		public User AssignedToFk { get; set; }
		
    }
}