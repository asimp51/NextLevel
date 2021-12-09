using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.HSE
{
	[Table("HSECategories")]
    public class HSECategory : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual string Name { get; set; }
		
		public virtual int? Type { get; set; }
		
		public virtual string Unit { get; set; }
		
		public virtual string Fonticon { get; set; }
		
		public virtual bool IsShow { get; set; }

		public virtual bool Favorite { get; set; }

		public virtual bool Reminder { get; set; }
		public virtual int? Frequency { get; set; }
		public virtual int? Impact { get; set; }
		public virtual int? Goal { get; set; }





	}
}