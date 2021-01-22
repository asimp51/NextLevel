using Abp.Application.Services.Dto;
using System;

namespace GRC.HSE.Master.Operations.Dtos
{
    public class GetAllTblHSEEmployeeCategoriesForExcelInput
    {
		public string Filter { get; set; }

		public string EmployeeCategoryNameFilter { get; set; }



    }
}