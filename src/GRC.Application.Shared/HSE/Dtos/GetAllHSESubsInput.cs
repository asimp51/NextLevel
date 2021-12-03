using Abp.Application.Services.Dto;
using System;

namespace GRC.HSE.Dtos
{
    public class GetAllHSESubsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public int? MaxHSEMainIdFilter { get; set; }
		public int? MinHSEMainIdFilter { get; set; }

		public int? UnitFilter { get; set; }


		 public string HSECategoryNameFilter { get; set; }

		 
    }
}