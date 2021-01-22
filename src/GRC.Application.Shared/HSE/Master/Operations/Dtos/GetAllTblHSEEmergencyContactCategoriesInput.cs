using Abp.Application.Services.Dto;
using System;

namespace GRC.HSE.Master.Operations.Dtos
{
    public class GetAllTblHSEEmergencyContactCategoriesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string EmergencyContactCategoryNameFilter { get; set; }

		public int IsActiveFilter { get; set; }



    }
}