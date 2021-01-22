using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.FSMS.Master.PRP.Monitoring.Cleaning
{
	[Table("tblFSConditions")]
    public class TblFSCondition : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		[Required]
		public virtual string Condition { get; set; }
		

    }
}