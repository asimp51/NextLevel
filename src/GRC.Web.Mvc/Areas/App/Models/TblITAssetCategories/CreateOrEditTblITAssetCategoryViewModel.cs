using GRC.ISMS.Master.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblITAssetCategories
{
    public class CreateOrEditTblITAssetCategoryViewModel
    {
       public CreateOrEditTblITAssetCategoryDto TblITAssetCategory { get; set; }

	   
       
	   public bool IsEditMode => TblITAssetCategory.Id.HasValue;
    }
}