using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.FSMS.Master.PRP.Monitoring.Cleaning
{
	[Table("tblFSItems")]
    public class TblFSItem : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		[Required]
		public virtual string Item { get; set; }
		

    }
}