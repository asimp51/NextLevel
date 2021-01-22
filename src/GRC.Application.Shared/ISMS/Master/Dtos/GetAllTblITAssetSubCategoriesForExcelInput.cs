using Abp.Application.Services.Dto;
using System;

namespace GRC.ISMS.Master.Dtos
{
    public class GetAllTblITAssetSubCategoriesForExcelInput
    {
		public string Filter { get; set; }

		public string AssetSubCategoryNameFilter { get; set; }


		 public string TblAssetCategoryAssetCategoryFilter { get; set; }

		 
    }
}