using Abp.Application.Services.Dto;
using System;

namespace GRC.ISMS.Master.Dtos
{
    public class GetAllTblITIncidentCategoriesForExcelInput
    {
		public string Filter { get; set; }

		public string IncidentCategoryFilter { get; set; }



    }
}