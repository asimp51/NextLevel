
using System;
using Abp.Application.Services.Dto;

namespace GRC.ISMS.Master.Dtos
{
    public class TblITAssetSubCategoryDto : EntityDto
    {
		public string AssetSubCategoryName { get; set; }


		 public int AssetCategoryId { get; set; }

		 
    }
}