using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.Inspection
{
	[Table("EventSubCategories")]
    public class EventSubCategory : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual string SubCategory { get; set; }
		
		public virtual int? EventId { get; set; }
        public virtual bool IsStatic { get; set; }


    }
}