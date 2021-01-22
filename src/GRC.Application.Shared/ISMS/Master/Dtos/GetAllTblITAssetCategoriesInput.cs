using Abp.Application.Services.Dto;
using System;

namespace GRC.ISMS.Master.Dtos
{
    public class GetAllTblITAssetCategoriesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string AssetCategoryFilter { get; set; }



    }
}