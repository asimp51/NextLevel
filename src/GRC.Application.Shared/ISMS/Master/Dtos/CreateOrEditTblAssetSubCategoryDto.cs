
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.ISMS.Master.Dtos
{
    public class CreateOrEditTblAssetSubCategoryDto : EntityDto<int?>
    {

		[Required]
		public string AssetSubCategoryName { get; set; }
		
		
		 public int TblAssetCategoryId { get; set; }
		 
		 
    }
}