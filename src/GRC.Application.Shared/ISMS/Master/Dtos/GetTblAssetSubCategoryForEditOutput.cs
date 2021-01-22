using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.ISMS.Master.Dtos
{
    public class GetTblAssetSubCategoryForEditOutput
    {
		public CreateOrEditTblAssetSubCategoryDto TblAssetSubCategory { get; set; }

		public string TblAssetCategoryAssetCategory { get; set;}


    }
}