using Abp.Application.Services.Dto;
using System;

namespace GRC.QMS.Master.Operations.Dtos
{
    public class GetAllTblQMSIncomingMaterialCategoriesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string IncomingMaterialCategoryNameFilter { get; set; }



    }
}