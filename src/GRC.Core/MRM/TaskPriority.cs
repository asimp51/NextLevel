using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.MRM
{
	[Table("TaskPriorities")]
    public class TaskPriority : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual string PriorityName { get; set; }
		
		public virtual string Color { get; set; }
		public virtual string Icon { get; set; }


	}
}