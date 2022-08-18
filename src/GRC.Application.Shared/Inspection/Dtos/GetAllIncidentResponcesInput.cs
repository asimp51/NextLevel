using Abp.Application.Services.Dto;
using System;

namespace GRC.Inspection.Dtos
{
    public class GetAllIncidentResponcesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public int? MaxReportableFilter { get; set; }
		public int? MinReportableFilter { get; set; }

		public string ExternalOrganizationFilter { get; set; }

		public int? MaxWhoNoifiedFilter { get; set; }
		public int? MinWhoNoifiedFilter { get; set; }

		public DateTime? MaxNotifiedDateFilter { get; set; }
		public DateTime? MinNotifiedDateFilter { get; set; }

		public int? MaxPriorIncidentFilter { get; set; }
		public int? MinPriorIncidentFilter { get; set; }

		public int? MaxIncidentConditionFilter { get; set; }
		public int? MinIncidentConditionFilter { get; set; }

		public int? MaxIncidentRiskFilter { get; set; }
		public int? MinIncidentRiskFilter { get; set; }

		public int? MaxDirectCauseFilter { get; set; }
		public int? MinDirectCauseFilter { get; set; }

		public int? MaxRCAFilter { get; set; }
		public int? MinRCAFilter { get; set; }

		public string RCADescriptionFilter { get; set; }

		public int? MaxLWDFilter { get; set; }
		public int? MinLWDFilter { get; set; }

		public int? MaxIncidentCostIdFilter { get; set; }
		public int? MinIncidentCostIdFilter { get; set; }

		public int? MaxInvestigationRequiredFilter { get; set; }
		public int? MinInvestigationRequiredFilter { get; set; }

		public DateTime? MaxTargetDateFilter { get; set; }
		public DateTime? MinTargetDateFilter { get; set; }

		public int? MaxIncidentCalculatorIdFilter { get; set; }
		public int? MinIncidentCalculatorIdFilter { get; set; }


		 public string UserNameFilter { get; set; }

		 		 public string IncidentIncidentCodeFilter { get; set; }

		 
    }
}