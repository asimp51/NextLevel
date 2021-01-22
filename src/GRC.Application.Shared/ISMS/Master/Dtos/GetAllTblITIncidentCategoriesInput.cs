using Abp.Application.Services.Dto;
using System;

namespace GRC.ISMS.Master.Dtos
{
    public class GetAllTblITIncidentCategoriesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string IncidentCategoryFilter { get; set; }



    }
}