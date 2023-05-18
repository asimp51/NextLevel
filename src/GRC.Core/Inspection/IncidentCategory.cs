using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.Inspection
{
	[Table("IncidentCategories")]
    public class IncidentCategory : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		[Required]
		public virtual string CategoryName { get; set; }
		
		public virtual string Fonticon { get; set; }
		
		public virtual bool IsShow { get; set; }
		
		public virtual bool Favorite { get; set; }
		
		public virtual bool LinkedImage { get; set; }
        public virtual bool IsStatic { get; set; }


    }
}