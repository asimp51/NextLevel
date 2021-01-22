using Abp.Application.Services.Dto;
using System;

namespace GRC.HSE.Master.Operations.Dtos
{
    public class GetAllTblHSEEmergencyContactCategoriesForExcelInput
    {
		public string Filter { get; set; }

		public string EmergencyContactCategoryNameFilter { get; set; }

		public int IsActiveFilter { get; set; }



    }
}