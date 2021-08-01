using Abp.Application.Services.Dto;
using System;

namespace GRC.MRM.Dtos
{
    public class GetAllAgendaTasksInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public int? MaxTaskStatusFilter { get; set; }
		public int? MinTaskStatusFilter { get; set; }

		public int? MaxTaskPriorityFilter { get; set; }
		public int? MinTaskPriorityFilter { get; set; }

		public string FilePathFilter { get; set; }

		public string TaskTitleFilter { get; set; }

		public int? MaxModuleIdFilter { get; set; }
		public int? MinModuleIdFilter { get; set; }

		public int? MaxProgressFilter { get; set; }
		public int? MinProgressFilter { get; set; }

		public int? MaxMasterRecordIdFilter { get; set; }
		public int? MinMasterRecordIdFilter { get; set; }

		public string ScoreFilter { get; set; }

		public int? MaxResultTypeFilter { get; set; }
		public int? MinResultTypeFilter { get; set; }

		public string ResultTypeNameFilter { get; set; }

		public string StartValueFilter { get; set; }

		public string TargetValueFilter { get; set; }


		 public string UserNameFilter { get; set; }
		public int Id { get; set; }


	}
}