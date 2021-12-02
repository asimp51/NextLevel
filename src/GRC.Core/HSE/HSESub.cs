using GRC.HSE;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.HSE
{
	[Table("HSESubs")]
    public class HSESub : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual int? HSEMainId { get; set; }
		
		public virtual string Unit { get; set; }
		

		public virtual int? HSECategoryId { get; set; }
		
        [ForeignKey("HSECategoryId")]
		public HSECategory HSECategoryFk { get; set; }
		
    }
}