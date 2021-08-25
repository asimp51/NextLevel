using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.Test
{
	[Table("Testers")]
    public class Tester : Entity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual string Description { get; set; }
		
		public virtual string Color { get; set; }
		
		public virtual string Code { get; set; }
		
		public virtual int? ParentId { get; set; }
		

    }
}