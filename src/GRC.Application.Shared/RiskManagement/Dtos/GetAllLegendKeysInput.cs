using Abp.Application.Services.Dto;
using System;

namespace GRC.RiskManagement.Dtos
{
    public class GetAllLegendKeysInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string NameFilter { get; set; }

		public string DescriptionFilter { get; set; }

		public string ColorFilter { get; set; }

		public int IsActiveFilter { get; set; }

		public int? MaxMinFilter { get; set; }
		public int? MinMinFilter { get; set; }

		public int? MaxMaxFilter { get; set; }
		public int? MinMaxFilter { get; set; }



    }
}