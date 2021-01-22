using GRC.OrganizationContext;
using GRC.OrganizationContext;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.OrganizationContext
{
	[Table("ContextIssues")]
    public class ContextIssue : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			


		public virtual int? IssueTypeId { get; set; }
		
        [ForeignKey("IssueTypeId")]
		public IssueType IssueTypeFk { get; set; }
		
		public virtual int IssueCategoryId { get; set; }
		
        [ForeignKey("IssueCategoryId")]
		public IssueCategory IssueCategoryFk { get; set; }
		
    }
}