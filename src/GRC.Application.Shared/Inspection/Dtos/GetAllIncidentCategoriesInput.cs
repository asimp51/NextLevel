using Abp.Application.Services.Dto;
using System;

namespace GRC.Inspection.Dtos
{
    public class GetAllIncidentCategoriesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string CategoryNameFilter { get; set; }

		public string FonticonFilter { get; set; }

		public int IsShowFilter { get; set; }

		public int FavoriteFilter { get; set; }

		public int LinkedImageFilter { get; set; }



    }
}