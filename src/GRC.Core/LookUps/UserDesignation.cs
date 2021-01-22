using GRC.LookUps;
using GRC.Authorization.Users;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.LookUps
{
	[Table("UserDesignations")]
    public class UserDesignation : CreationAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			


		public virtual int? DesignationId { get; set; }
		
        [ForeignKey("DesignationId")]
		public LTDesignation DesignationFk { get; set; }
		
		public virtual long? UserId { get; set; }
		
        [ForeignKey("UserId")]
		public User UserFk { get; set; }
		
    }
}