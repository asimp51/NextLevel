using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.ISMS.App.Asset.Dtos
{
    public class GetTblITAssetRegisterForEditOutput
    {
		public CreateOrEditTblITAssetRegisterDto TblITAssetRegister { get; set; }

		public string TblITAssetCategoryAssetCategory { get; set;}

		public string TblITAssetSubCategoryAssetSubCategoryName { get; set;}

		public string UserName { get; set;}


    }
}