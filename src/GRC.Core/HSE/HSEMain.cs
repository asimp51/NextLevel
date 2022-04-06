using GRC.HSE;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.HSE
{
	[Table("HSEMains")]
    public class HSEMain : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
		public virtual string HSECode { get; set; }


		public virtual DateTime? ReportingPeriod { get; set; }
		public virtual DateTime? ReportingPeriodEnd { get; set; }


		public virtual int? HSESiteId { get; set; }
		
        [ForeignKey("HSESiteId")]
		public HSESite HSESiteFk { get; set; }
		
    }
}