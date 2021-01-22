using Abp.Application.Services.Dto;
using System;

namespace GRC.HSE.Master.Operations.Dtos
{
    public class GetAllTblHSEEmployeeCategoriesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string EmployeeCategoryNameFilter { get; set; }



    }
}