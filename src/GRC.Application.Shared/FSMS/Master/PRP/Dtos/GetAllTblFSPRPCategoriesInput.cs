using Abp.Application.Services.Dto;
using System;

namespace GRC.FSMS.Master.PRP.Dtos
{
    public class GetAllTblFSPRPCategoriesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string PRPCategoryNameFilter { get; set; }



    }
}