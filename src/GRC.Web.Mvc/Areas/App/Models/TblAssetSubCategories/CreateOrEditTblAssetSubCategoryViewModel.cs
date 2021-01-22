using GRC.ISMS.Master.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblAssetSubCategories
{
    public class CreateOrEditTblAssetSubCategoryViewModel
    {
       public CreateOrEditTblAssetSubCategoryDto TblAssetSubCategory { get; set; }

	   		public string TblAssetCategoryAssetCategory { get; set;}


       public List<TblAssetSubCategoryTblAssetCategoryLookupTableDto> TblAssetSubCategoryTblAssetCategoryList { get; set;}


	   public bool IsEditMode => TblAssetSubCategory.Id.HasValue;
    }
}