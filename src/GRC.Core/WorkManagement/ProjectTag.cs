using GRC.WorkManagement;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using Abp.Auditing;

namespace GRC.WorkManagement
{
	[Table("ProjectTags")]
    [Audited]
    public class ProjectTag : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual string Tag { get; set; }
		

		public virtual int? ProjectId { get; set; }
		
        [ForeignKey("ProjectId")]
		public Project ProjectFk { get; set; }
		
    }
}