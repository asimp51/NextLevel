using Abp.Application.Services.Dto;
using System;

namespace GRC.OrganizationContext.Dtos
{
    public class GetAllIssueCategoriesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string IssueCategoryNameFilter { get; set; }



    }
}