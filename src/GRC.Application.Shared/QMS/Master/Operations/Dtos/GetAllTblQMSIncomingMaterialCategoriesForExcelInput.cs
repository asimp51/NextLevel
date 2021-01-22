using Abp.Application.Services.Dto;
using System;

namespace GRC.QMS.Master.Operations.Dtos
{
    public class GetAllTblQMSIncomingMaterialCategoriesForExcelInput
    {
		public string Filter { get; set; }

		public string IncomingMaterialCategoryNameFilter { get; set; }



    }
}