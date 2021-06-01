using Abp.Application.Services.Dto;
using System;

namespace GRC.ObjectiveManagement.Dtos
{
    public class GetAllObjectivesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string DescriptionFilter { get; set; }

		public int IsArchieveFilter { get; set; }

		public string ScoreFilter { get; set; }

		public string ObjectivePeriodFilter { get; set; }


		 public string ObjectiveLevelLevelNameFilter { get; set; }

		 		 public string OrganizationUnitDisplayNameFilter { get; set; }

		 		 public string UserNameFilter { get; set; }

		 		 public string LTMonitoringFrequencyFrequencyNameFilter { get; set; }

		 		 public string LTProcessProcessNameFilter { get; set; }

		 
    }
}