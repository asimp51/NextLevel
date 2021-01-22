using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.QMS.Master.OrganizationContext
{
	[Table("tblQMSIssueCategories")]
    public class TblQMSIssueCategory : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual string IssueCategoryName { get; set; }
		

    }
}