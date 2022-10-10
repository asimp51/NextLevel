using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.MRM
{
	[Table("TaskStatuses")]
    public class TaskStatus : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual string TaskName { get; set; }
		
		public virtual string Color { get; set; }
		public virtual string Icon { get; set; }

		public virtual int SerialNo { get; set; }

	}
}