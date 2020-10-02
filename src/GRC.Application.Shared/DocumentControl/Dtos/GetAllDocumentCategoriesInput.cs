using Abp.Application.Services.Dto;
using System;

namespace GRC.DocumentControl.Dtos
{
    public class GetAllDocumentCategoriesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string DocumentCategoryNameFilter { get; set; }



    }
}