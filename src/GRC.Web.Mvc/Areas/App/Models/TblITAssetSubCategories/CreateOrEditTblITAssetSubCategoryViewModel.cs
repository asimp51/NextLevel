using GRC.ISMS.Master.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblITAssetSubCategories
{
    public class CreateOrEditTblITAssetSubCategoryViewModel
    {
       public CreateOrEditTblITAssetSubCategoryDto TblITAssetSubCategory { get; set; }

	   		public string TblAssetCategoryAssetCategory { get; set;}


       public List<TblITAssetSubCategoryTblAssetCategoryLookupTableDto> TblITAssetSubCategoryTblAssetCategoryList { get; set;}


	   public bool IsEditMode => TblITAssetSubCategory.Id.HasValue;
    }
}