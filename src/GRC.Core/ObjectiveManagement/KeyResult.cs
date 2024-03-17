using GRC.Authorization.Users;
using GRC.ObjectiveManagement;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.ObjectiveManagement
{
	[Table("KeyResults")]
    public class KeyResult : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual string Title { get; set; }
		
		public virtual int? ResultType { get; set; }
		
		public virtual string ResultTypeName { get; set; }
		
		public virtual string StartValue { get; set; }
		
		public virtual string TargetValue { get; set; }
		
		public virtual int? Status { get; set; }
		
		public virtual decimal? Progress { get; set; }
		
		public virtual DateTime? DueDate { get; set; }
		

		public virtual long? UserId { get; set; }
		
        [ForeignKey("UserId")]
		public User UserFk { get; set; }
		
		public virtual int? ObjectiveId { get; set; }
		
        [ForeignKey("ObjectiveId")]
		public Objective ObjectiveFk { get; set; }

        public virtual int? ParentId { get; set; }

        public virtual int? Type { get; set; }


    }
}