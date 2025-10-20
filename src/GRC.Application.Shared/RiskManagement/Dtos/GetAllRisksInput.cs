using Abp.Application.Services.Dto;
using System;

namespace GRC.RiskManagement.Dtos
{
    public class GetAllRisksInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string TitleFilter { get; set; }

		public string DescriptionFilter { get; set; }

		public int? MaxRiskTypeFilter { get; set; }
		public int? MinRiskTypeFilter { get; set; }

		public int? MaxRiskScopeFilter { get; set; }
		public int? MinRiskScopeFilter { get; set; }

		public DateTime? MaxDueDateFilter { get; set; }
		public DateTime? MinDueDateFilter { get; set; }
		public DateTime? CreationTime { get; set; }

        public int? RiskAutoCodeFilter { get; set; }
        public string OrganizationUnitDisplayNameFilter { get; set; }
        public int? RiskAssessmentTypeFilter { get; set; }

        public int? OrganizationUnitDisplayNameFilter1 { get; set; }
      

    }
}