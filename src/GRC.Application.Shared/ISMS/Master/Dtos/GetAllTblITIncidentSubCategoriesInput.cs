using Abp.Application.Services.Dto;
using System;

namespace GRC.ISMS.Master.Dtos
{
    public class GetAllTblITIncidentSubCategoriesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string IncidentSubCategoryFilter { get; set; }


		 public string TblITIncidentCategoryIncidentCategoryFilter { get; set; }

		 
    }
}