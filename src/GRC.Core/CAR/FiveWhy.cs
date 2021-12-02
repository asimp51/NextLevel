using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.CAR
{
	[Table("FiveWhies")]
    public class FiveWhy : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual string Question { get; set; }
		
		public virtual int ParentId { get; set; }
		
		public virtual string Code { get; set; }
		
		public virtual string Color { get; set; }
		

    }
}