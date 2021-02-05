using GRC.ObjectiveManagement;
using GRC.Authorization.Users;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.ObjectiveManagement
{
	[Table("ObjectiveResponsibilities")]
    public class ObjectiveResponsibility : AuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			


		public virtual int ObjectiveId { get; set; }
		
        [ForeignKey("ObjectiveId")]
		public Objective ObjectiveFk { get; set; }
		
		public virtual long UserId { get; set; }
		
        [ForeignKey("UserId")]
		public User UserFk { get; set; }
		
    }
}