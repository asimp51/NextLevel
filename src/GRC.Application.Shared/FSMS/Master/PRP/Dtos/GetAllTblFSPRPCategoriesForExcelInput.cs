using Abp.Application.Services.Dto;
using System;

namespace GRC.FSMS.Master.PRP.Dtos
{
    public class GetAllTblFSPRPCategoriesForExcelInput
    {
		public string Filter { get; set; }

		public string PRPCategoryNameFilter { get; set; }



    }
}