using Abp.Application.Services.Dto;
using System;

namespace GRC.QMS.Master.DocumentControl.Dtos
{
    public class GetAllTblQMSDocumentCategoriesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string DocumentCategoryNameFilter { get; set; }



    }
}