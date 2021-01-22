
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.ISMS.Master.Dtos
{
    public class CreateOrEditTblITAssetCategoryDto : EntityDto<int?>
    {

		[Required]
		public string AssetCategory { get; set; }
		
		

    }
}