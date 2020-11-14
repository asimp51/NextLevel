using Abp.Application.Services.Dto;
using System;

namespace GRC.ObjectiveManagement.Dtos
{
    public class GetAllObjectivesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public int? MaxObjectiveLevelIdFilter { get; set; }
		public int? MinObjectiveLevelIdFilter { get; set; }

		public long? MaxDepartmentIdFilter { get; set; }
		public long? MinDepartmentIdFilter { get; set; }

		public int? MaxProcessIdFilter { get; set; }
		public int? MinProcessIdFilter { get; set; }

		public int? MaxResponsibilityFilter { get; set; }
		public int? MinResponsibilityFilter { get; set; }

		public string DescriptionFilter { get; set; }

		public int? MaxMonitoringIdFilter { get; set; }
		public int? MinMonitoringIdFilter { get; set; }



    }
}