using Abp.Application.Services.Dto;
using System;

namespace GRC.HSE.Dtos
{
    public class GetAllHSECategoriesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string NameFilter { get; set; }

		public int? MaxTypeFilter { get; set; }
		public int? MinTypeFilter { get; set; }

		public string UnitFilter { get; set; }

		public string FonticonFilter { get; set; }

		public int IsShowFilter { get; set; }



    }
}