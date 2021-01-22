using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.OrganizationContext
{
	[Table("ContextImpacts")]
    public class ContextImpact : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual int ContextIssueId { get; set; }
		
		public virtual string PositiveImapct { get; set; }
		
		public virtual string NegativeImpact { get; set; }
		

    }
}