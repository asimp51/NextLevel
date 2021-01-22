using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.QMS.Master.Operations
{
	[Table("tblQMSProductCategories")]
    public class TblQMSProductCategory : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		[Required]
		public virtual string ProductCategoryName { get; set; }
		

    }
}