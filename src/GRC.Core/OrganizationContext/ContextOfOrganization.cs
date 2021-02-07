using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.OrganizationContext
{
	[Table("ContextOfOrganizations")]
    public class ContextOfOrganization : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		[Required]
		public virtual string Question { get; set; }
		
		[Required]
		public virtual string Answer { get; set; }
		

    }
}