using Abp.Application.Services.Dto;
using System;

namespace GRC.WorkManagement.Dtos
{
    public class GetAllProjectsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string NameFilter { get; set; }
		public int Id { get; set; }

		public int? Priority { get; set; }

		public int? Status { get; set; }



		public DateTime? Startdate { get; set; }

		public DateTime? Enddate { get; set; }
		public string DescriptionFilter { get; set; }

		public int? MaxAccessTypeFilter { get; set; }
		public int? MinAccessTypeFilter { get; set; }

		public string IconFilter { get; set; }

		public string ColorFilter { get; set; }

		public DateTime? MaxStartdateFilter { get; set; }
		public DateTime? MinStartdateFilter { get; set; }

		public DateTime? MaxEnddateFilter { get; set; }
		public DateTime? MinEnddateFilter { get; set; }



    }
}