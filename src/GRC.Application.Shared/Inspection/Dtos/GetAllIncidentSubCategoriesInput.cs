using Abp.Application.Services.Dto;
using System;

namespace GRC.Inspection.Dtos
{
    public class GetAllIncidentSubCategoriesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string NameFilter { get; set; }

		public string FonticonFilter { get; set; }


		 public string IncidentCategoryCategoryNameFilter { get; set; }

		 
    }
}