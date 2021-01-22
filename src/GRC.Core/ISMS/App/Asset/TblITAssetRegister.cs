using GRC.ISMS.Master;
using GRC.ISMS.Master;
using GRC.Authorization.Users;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.ISMS.App.Asset
{
	[Table("tblITAssetRegisters")]
    public class TblITAssetRegister : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		[Required]
		public virtual string AssetName { get; set; }
		
		public virtual int AssetClassification { get; set; }
		
		public virtual int Confidentiality { get; set; }
		
		public virtual int Integrity { get; set; }
		
		public virtual int Availability { get; set; }
		
		public virtual int AssetValue { get; set; }
		
		public virtual int ModerateValue { get; set; }
		

		public virtual int AssetCategoryId { get; set; }
		
        [ForeignKey("AssetCategoryId")]
		public TblITAssetCategory AssetCategoryFk { get; set; }
		
		public virtual int AssetSubCategoryId { get; set; }
		
        [ForeignKey("AssetSubCategoryId")]
		public TblITAssetSubCategory AssetSubCategoryFk { get; set; }
		
		public virtual long AssetOwnerId { get; set; }
		
        [ForeignKey("AssetOwnerId")]
		public User AssetOwnerFk { get; set; }
		
    }
}