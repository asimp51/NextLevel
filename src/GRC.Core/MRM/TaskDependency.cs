using GRC.MRM;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using Abp.Auditing;

namespace GRC.MRM
{
	[Table("TaskDependencies")]
    [Audited]
    public class TaskDependency : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual int? Type { get; set; }
		
		public virtual int? Offset { get; set; }
		

		public virtual int? TodolistId { get; set; }
		
        [ForeignKey("TodolistId")]
		public Todolist TodolistFk { get; set; }
		
    }
}