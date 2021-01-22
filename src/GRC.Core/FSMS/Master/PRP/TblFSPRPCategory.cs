using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.FSMS.Master.PRP
{
	[Table("tblFSPRPCategories")]
    public class TblFSPRPCategory : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		[Required]
		public virtual string PRPCategoryName { get; set; }
		

    }
}