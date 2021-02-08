using Abp.Application.Services.Dto;
using System;

namespace GRC.Inspection.Dtos
{
    public class GetAllIncidentCategoriesForExcelInput
    {
		public string Filter { get; set; }

		public string CategoryNameFilter { get; set; }



    }
}