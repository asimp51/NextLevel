using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.InternalAudit
{
	[Table("ChecklistMasters")]
    public class ChecklistMaster : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual string MainClauseTitle { get; set; }
		
		public virtual int ManagementSystemTypeId { get; set; }
		
		public virtual int ChecklistDetailId { get; set; }
		

    }
}