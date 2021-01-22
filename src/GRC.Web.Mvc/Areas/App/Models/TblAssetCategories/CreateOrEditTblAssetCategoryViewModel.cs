using GRC.ISMS.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblAssetCategories
{
    public class CreateOrEditTblAssetCategoryViewModel
    {
       public CreateOrEditTblAssetCategoryDto TblAssetCategory { get; set; }

	   
       
	   public bool IsEditMode => TblAssetCategory.Id.HasValue;
    }
}