using GRC.OrganizationContext;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.OrganizationContext
{
	[Table("InternalIssues")]
    public class InternalIssue : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual int IssueTypeId { get; set; }
		

		public virtual int? IssueCategoryId { get; set; }
		
        [ForeignKey("IssueCategoryId")]
		public IssueCategory IssueCategoryFk { get; set; }
		
    }
}