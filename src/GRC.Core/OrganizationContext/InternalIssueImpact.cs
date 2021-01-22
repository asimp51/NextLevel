using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.OrganizationContext
{
	[Table("InternalIssueImpacts")]
    public class InternalIssueImpact : AuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual int InternalIssueId { get; set; }
		
		public virtual string PositiveImpact { get; set; }
		
		public virtual string NegativeImpact { get; set; }
		

    }
}