using Abp.Application.Services.Dto;
using System;

namespace GRC.MRM.Dtos
{
    public class GetAllTaskDependenciesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public int? MaxTypeFilter { get; set; }
		public int? MinTypeFilter { get; set; }

		public int? MaxOffsetFilter { get; set; }
		public int? MinOffsetFilter { get; set; }


		 public string TodolistTitleFilter { get; set; }

		 
    }
}