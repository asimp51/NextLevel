using Abp.Application.Services.Dto;
using System;

namespace GRC.HSE.Master.Planning.Dtos
{
    public class GetAllTblHSEHazardSubCategoriesForExcelInput
    {
		public string Filter { get; set; }

		public string HazardSubCategoryNameFilter { get; set; }


		 public string TblHSEHazardCategoryHazardCategoryNameFilter { get; set; }

		 
    }
}