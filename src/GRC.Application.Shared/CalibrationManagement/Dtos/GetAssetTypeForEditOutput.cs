using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.CalibrationManagement.Dtos
{
    public class GetAssetTypeForEditOutput
    {
		public CreateOrEditAssetTypeDto AssetType { get; set; }


    }
}