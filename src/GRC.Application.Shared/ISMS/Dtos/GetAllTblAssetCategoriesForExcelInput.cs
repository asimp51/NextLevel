using Abp.Application.Services.Dto;
using System;

namespace GRC.ISMS.Dtos
{
    public class GetAllTblAssetCategoriesForExcelInput
    {
		public string Filter { get; set; }

		public string AssetCategoryFilter { get; set; }



    }
}