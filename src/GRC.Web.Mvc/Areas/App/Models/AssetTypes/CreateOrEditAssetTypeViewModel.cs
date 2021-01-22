using GRC.CalibrationManagement.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.AssetTypes
{
    public class CreateOrEditAssetTypeViewModel
    {
       public CreateOrEditAssetTypeDto AssetType { get; set; }

	   
       
	   public bool IsEditMode => AssetType.Id.HasValue;
    }
}