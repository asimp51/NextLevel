using GRC.ISMS;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.ISMS.Master
{
	[Table("tblAssetSubCategories")]
    public class TblAssetSubCategory : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		[Required]
		public virtual string AssetSubCategoryName { get; set; }
		

		public virtual int TblAssetCategoryId { get; set; }
		
        [ForeignKey("TblAssetCategoryId")]
		public TblAssetCategory TblAssetCategoryFk { get; set; }
		
    }
}