using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.OrganizationContext
{
	[Table("ExternalIssueImpacts")]
    public class ExternalIssueImpact : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual int ExternalIssueId { get; set; }
		
		public virtual string PositiveImpact { get; set; }
		
		public virtual string NegativeImpact { get; set; }
		

    }
}