using Abp.Application.Services.Dto;
using System;

namespace GRC.QMS.Master.Operations.Dtos
{
    public class GetAllTblQMSProductCategoriesForExcelInput
    {
		public string Filter { get; set; }

		public string ProductCategoryNameFilter { get; set; }



    }
}