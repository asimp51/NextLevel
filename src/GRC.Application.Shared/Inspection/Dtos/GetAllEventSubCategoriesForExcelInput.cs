using Abp.Application.Services.Dto;
using System;

namespace GRC.Inspection.Dtos
{
    public class GetAllEventSubCategoriesForExcelInput
    {
		public string Filter { get; set; }

		public string SubCategoryFilter { get; set; }

		public int? MaxEventIdFilter { get; set; }
		public int? MinEventIdFilter { get; set; }



    }
}