using Abp.Application.Services.Dto;
using System;

namespace GRC.HSE.Master.Operations.Dtos
{
    public class GetAllTblHSEIncidentCategoriesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string IncidentCategoryNameFilter { get; set; }



    }
}