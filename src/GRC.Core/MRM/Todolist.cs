using GRC.Authorization.Users;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using Abp.Auditing;

namespace GRC.MRM
{
	[Table("Todolists")]
    [Audited]
    public class Todolist : AuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		[Required]
		public virtual string Title { get; set; }
		
		public virtual string Description { get; set; }
		
		public virtual DateTime DueDate { get; set; }
		
		public virtual int TaskId { get; set; }
		
		public virtual int Progress { get; set; }
		
		public virtual bool IsCompleted { get; set; }
		

		public virtual long? AssignedTo { get; set; }
		
        [ForeignKey("AssignedTo")]
		public User AssignedToFk { get; set; }
		
    }
}