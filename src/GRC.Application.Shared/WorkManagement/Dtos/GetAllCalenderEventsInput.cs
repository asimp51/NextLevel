using Abp.Application.Services.Dto;
using System;

namespace GRC.WorkManagement.Dtos
{
    public class GetAllCalenderEventsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string titleFilter { get; set; }

		public string descriptionFilter { get; set; }

		public DateTime? Maxevent_startFilter { get; set; }
		public DateTime? Minevent_startFilter { get; set; }

		public DateTime? Maxevent_endFilter { get; set; }
		public DateTime? Minevent_endFilter { get; set; }

		public int all_dayFilter { get; set; }


		 public string ProjectNameFilter { get; set; }

		 
    }
}