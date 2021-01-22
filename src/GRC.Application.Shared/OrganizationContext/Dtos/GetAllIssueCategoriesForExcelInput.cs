using Abp.Application.Services.Dto;
using System;

namespace GRC.OrganizationContext.Dtos
{
    public class GetAllIssueCategoriesForExcelInput
    {
		public string Filter { get; set; }

		public string IssueCategoryNameFilter { get; set; }



    }
}