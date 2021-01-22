using Abp.Application.Services.Dto;
using System;

namespace GRC.HSE.Master.Planning.Dtos
{
    public class GetAllTblHSEHazardCategoriesForExcelInput
    {
		public string Filter { get; set; }

		public string HazardCategoryNameFilter { get; set; }



    }
}