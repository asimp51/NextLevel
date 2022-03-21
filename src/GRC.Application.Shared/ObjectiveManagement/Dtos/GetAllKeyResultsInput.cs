using Abp.Application.Services.Dto;
using System;

namespace GRC.ObjectiveManagement.Dtos
{
    public class GetAllKeyResultsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string TitleFilter { get; set; }

		public int? MaxResultTypeFilter { get; set; }
		public int? MinResultTypeFilter { get; set; }

		public string ResultTypeNameFilter { get; set; }

		public string StartValueFilter { get; set; }

		public string TargetValueFilter { get; set; }


		 public string UserNameFilter { get; set; }

		 		 public string ObjectiveDescriptionFilter { get; set; }

		 
    }
}