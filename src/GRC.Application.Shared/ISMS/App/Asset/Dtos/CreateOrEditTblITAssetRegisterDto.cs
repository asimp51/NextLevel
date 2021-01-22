
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.ISMS.App.Asset.Dtos
{
    public class CreateOrEditTblITAssetRegisterDto : EntityDto<int?>
    {

		[Required]
		public string AssetName { get; set; }
		
		
		public int AssetClassification { get; set; }
		
		
		public int Confidentiality { get; set; }
		
		
		public int Integrity { get; set; }
		
		
		public int Availability { get; set; }
		
		
		public int AssetValue { get; set; }
		
		
		public int ModerateValue { get; set; }
		
		
		 public int AssetCategoryId { get; set; }
		 
		 		 public int AssetSubCategoryId { get; set; }
		 
		 		 public long AssetOwnerId { get; set; }
		 
		 
    }
}