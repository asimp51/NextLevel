using GRC.ISMS.App.Asset.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblITAssetRegisters
{
    public class CreateOrEditTblITAssetRegisterViewModel
    {
       public CreateOrEditTblITAssetRegisterDto TblITAssetRegister { get; set; }

	   		public string TblITAssetCategoryAssetCategory { get; set;}

		public string TblITAssetSubCategoryAssetSubCategoryName { get; set;}

		public string UserName { get; set;}


       public List<TblITAssetRegisterTblITAssetCategoryLookupTableDto> TblITAssetRegisterTblITAssetCategoryList { get; set;}

public List<TblITAssetRegisterTblITAssetSubCategoryLookupTableDto> TblITAssetRegisterTblITAssetSubCategoryList { get; set;}

public List<TblITAssetRegisterUserLookupTableDto> TblITAssetRegisterUserList { get; set;}


	   public bool IsEditMode => TblITAssetRegister.Id.HasValue;
    }
}