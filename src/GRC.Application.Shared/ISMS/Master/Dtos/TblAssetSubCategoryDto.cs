
using System;
using Abp.Application.Services.Dto;

namespace GRC.ISMS.Master.Dtos
{
    public class TblAssetSubCategoryDto : EntityDto
    {
		public string AssetSubCategoryName { get; set; }


		 public int TblAssetCategoryId { get; set; }

		 
    }
}