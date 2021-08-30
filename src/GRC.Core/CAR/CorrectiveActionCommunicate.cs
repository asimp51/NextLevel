using GRC.Authorization.Users;
using GRC.CAR;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.CAR
{
	[Table("CorrectiveActionCommunicates")]
    public class CorrectiveActionCommunicate : Entity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			


		public virtual long? UserId { get; set; }
		
        [ForeignKey("UserId")]
		public User UserFk { get; set; }
		
		public virtual int? CorrectiveActionId { get; set; }
		
        [ForeignKey("CorrectiveActionId")]
		public CorrectiveAction CorrectiveActionFk { get; set; }
		
    }
}