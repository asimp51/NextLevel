using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.QMS.Master.OrganizationContext
{
	[Table("tblQMSIssueTypes")]
    public class TblQMSIssueType : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual string IssueTypeName { get; set; }
		

    }
}