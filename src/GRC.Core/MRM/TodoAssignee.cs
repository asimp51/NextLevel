using GRC.MRM;
using GRC.Authorization.Users;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using Abp.Auditing;

namespace GRC.MRM
{
	[Table("TodoAssignees")]
    [Audited]
    public class TodoAssignee : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			


		public virtual int? TodolistId { get; set; }
		
        [ForeignKey("TodolistId")]
		public Todolist TodolistFk { get; set; }
        public string QuizHistory { get; set; }

        public virtual long? UserId { get; set; }
		
        [ForeignKey("UserId")]
		public User UserFk { get; set; }
		
    }
}