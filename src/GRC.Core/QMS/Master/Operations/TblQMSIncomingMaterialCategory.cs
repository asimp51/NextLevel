using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.QMS.Master.Operations
{
	[Table("tblQMSIncomingMaterialCategories")]
    public class TblQMSIncomingMaterialCategory : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		[Required]
		public virtual string IncomingMaterialCategoryName { get; set; }
		

    }
}