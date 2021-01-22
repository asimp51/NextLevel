
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.CalibrationManagement.Dtos
{
    public class CreateOrEditAssetTypeDto : EntityDto<int?>
    {

		public string AssetTypeName { get; set; }
		
		

    }
}