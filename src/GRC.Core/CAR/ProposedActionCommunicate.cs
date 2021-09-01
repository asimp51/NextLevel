using GRC.CAR;
using GRC.Authorization.Users;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.CAR
{
	[Table("ProposedActionCommunicates")]
    public class ProposedActionCommunicate : Entity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			


		public virtual int? CorrectiveActionId { get; set; }
		
        [ForeignKey("CorrectiveActionId")]
		public CorrectiveAction CorrectiveActionFk { get; set; }
		
		public virtual long? UserId { get; set; }
		
        [ForeignKey("UserId")]
		public User UserFk { get; set; }
		
    }
}