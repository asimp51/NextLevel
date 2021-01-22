using GRC.ISMS;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.ISMS.Master
{
	[Table("tblITAssetSubCategories")]
    public class TblITAssetSubCategory : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		[Required]
		public virtual string AssetSubCategoryName { get; set; }
		

		public virtual int AssetCategoryId { get; set; }
		
        [ForeignKey("AssetCategoryId")]
		public TblAssetCategory AssetCategoryFk { get; set; }
		
    }
}