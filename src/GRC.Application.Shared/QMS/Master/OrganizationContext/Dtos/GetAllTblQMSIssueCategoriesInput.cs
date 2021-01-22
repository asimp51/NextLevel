using Abp.Application.Services.Dto;
using System;

namespace GRC.QMS.Master.OrganizationContext.Dtos
{
    public class GetAllTblQMSIssueCategoriesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string IssueCategoryNameFilter { get; set; }



    }
}