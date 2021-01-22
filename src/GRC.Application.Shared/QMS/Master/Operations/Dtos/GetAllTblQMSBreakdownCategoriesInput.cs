using Abp.Application.Services.Dto;
using System;

namespace GRC.QMS.Master.Operations.Dtos
{
    public class GetAllTblQMSBreakdownCategoriesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string BreakdownCategoryNameFilter { get; set; }



    }
}