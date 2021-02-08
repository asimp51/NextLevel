using Abp.Application.Services.Dto;
using System;

namespace GRC.Inspection.Dtos
{
    public class GetAllIncidentsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public int? MaxPriorityFilter { get; set; }
		public int? MinPriorityFilter { get; set; }

		public int? MaxStatusFilter { get; set; }
		public int? MinStatusFilter { get; set; }

		public DateTime? MaxDueDateFilter { get; set; }
		public DateTime? MinDueDateFilter { get; set; }

		public string IncidentNameFilter { get; set; }

		public string IncidentDescriptionFilter { get; set; }


		 public string UserNameFilter { get; set; }

		 		 public string IncidentCategoryCategoryNameFilter { get; set; }

		 
    }
}