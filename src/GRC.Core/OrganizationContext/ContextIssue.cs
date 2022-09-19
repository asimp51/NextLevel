using GRC.OrganizationContext;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using Abp.Organizations;
using System.Collections.Generic;

namespace GRC.OrganizationContext
{
	[Table("ContextIssues")]
    public class ContextIssue : FullAuditedEntity , IMayHaveTenant, IMayHaveOrganizationUnit
	{
			public int? TenantId { get; set; }
			


		public virtual int? IssueTypeId { get; set; }
		
        public virtual int? IssueCategoryId { get; set; }
		
        [ForeignKey("IssueCategoryId")]
		public IssueCategory IssueCategoryFk { get; set; }

		public virtual long? OrganizationUnitId { get; set; }

		[ForeignKey("OrganizationUnitId")]
		public OrganizationUnit OrganizationUnitFk { get; set; }

		public virtual List<ContextImpact> ContextImpacts { get; set; }

	}
}