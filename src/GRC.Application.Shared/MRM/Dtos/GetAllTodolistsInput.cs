using Abp.Application.Services.Dto;
using System;

namespace GRC.MRM.Dtos
{
    public class GetAllTodolistsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string TitleFilter { get; set; }

		public string DescriptionFilter { get; set; }

		public DateTime? MaxDueDateFilter { get; set; }
		public DateTime? MinDueDateFilter { get; set; }

	

		public int? MaxProgressFilter { get; set; }
		public int? MinProgressFilter { get; set; }


        public int? MaxStatusFilter { get; set; }
		public int? MinStatusFilter { get; set; }

		public int? MaxPriorityFilter { get; set; }
		public int? MinPriorityFilter { get; set; }

		public string FilePathFilter { get; set; }


		public int? MaxModuleIdFilter { get; set; }
		public int? MinModuleIdFilter { get; set; }


		public int? MaxMasterRecordIdFilter { get; set; }
		public int? MinMasterRecordIdFilter { get; set; }





        public string From { get; set; }
        public string To { get; set; }

        public string DueTo { get; set; }
        public string DueFrom { get; set; }

        public string Title { get; set; }


        public int? Status { get; set; }
        public int? Priority { get; set; }


        public int? Assignedby { get; set; }
        public int? Assignedto { get; set; }

        public bool ShowAll { get; set; }





        public int Id { get; set; }

		public string UserNameFilter { get; set; }

		 
    }
}