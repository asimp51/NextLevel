using Abp.Application.Services.Dto;
using System;

namespace GRC.QMS.Master.Operations.Dtos
{
    public class GetAllTblQMSProductCategoriesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string ProductCategoryNameFilter { get; set; }



    }
}