using Abp.Application.Services.Dto;
using System;

namespace GRC.Improvement.Dtos
{
    public class GetAllProjectResourcesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string DescriptionFilter { get; set; }


		 public string ImprovementProjectTitleFilter { get; set; }

		 		 public string RequiredResouseTitleFilter { get; set; }

		 
    }
}