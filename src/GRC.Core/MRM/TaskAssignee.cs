using GRC.Authorization.Users;
using GRC.MRM;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.MRM
{
	[Table("TaskAssignees")]
    public class TaskAssignee : Entity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			


		public virtual long? AssignedTo { get; set; }
		
        [ForeignKey("AssignedTo")]
		public User AssignedToFk { get; set; }
		
		public virtual int? AgendaTaskId { get; set; }
		
        [ForeignKey("AgendaTaskId")]
		public AgendaTask AgendaTaskFk { get; set; }
		
    }
}