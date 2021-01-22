using Abp.Application.Services.Dto;
using System;

namespace GRC.CalibrationManagement.Dtos
{
    public class GetAllAssetTypesForExcelInput
    {
		public string Filter { get; set; }

		public string AssetTypeNameFilter { get; set; }



    }
}