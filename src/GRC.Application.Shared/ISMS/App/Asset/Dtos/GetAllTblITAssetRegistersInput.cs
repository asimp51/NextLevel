using Abp.Application.Services.Dto;
using System;

namespace GRC.ISMS.App.Asset.Dtos
{
    public class GetAllTblITAssetRegistersInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string AssetNameFilter { get; set; }

		public int? MaxAssetClassificationFilter { get; set; }
		public int? MinAssetClassificationFilter { get; set; }

		public int? MaxConfidentialityFilter { get; set; }
		public int? MinConfidentialityFilter { get; set; }

		public int? MaxIntegrityFilter { get; set; }
		public int? MinIntegrityFilter { get; set; }

		public int? MaxAvailabilityFilter { get; set; }
		public int? MinAvailabilityFilter { get; set; }

		public int? MaxAssetValueFilter { get; set; }
		public int? MinAssetValueFilter { get; set; }

		public int? MaxModerateValueFilter { get; set; }
		public int? MinModerateValueFilter { get; set; }


		 public string TblITAssetCategoryAssetCategoryFilter { get; set; }

		 		 public string TblITAssetSubCategoryAssetSubCategoryNameFilter { get; set; }

		 		 public string UserNameFilter { get; set; }

		 
    }
}