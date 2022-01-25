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

		public string NameReportedbyFilter { get; set; }

		public string LocationFilter { get; set; }

		public string LatitudeFilter { get; set; }

		public string LongitudeFilter { get; set; }

		public DateTime? MaxIncidentDateFilter { get; set; }
		public DateTime? MinIncidentDateFilter { get; set; }

		public string ShiftFilter { get; set; }

		public int IsEmployeeFilter { get; set; }

		public string EmployeeNameFilter { get; set; }

		public string DetailInformationFilter { get; set; }

		public string SiteFilter { get; set; }

		public int? MaxClassificationFilter { get; set; }
		public int? MinClassificationFilter { get; set; }

		public int? MaxIsSafeFilter { get; set; }
		public int? MinIsSafeFilter { get; set; }

		public string ObservationSituationFilter { get; set; }

		public string ObservationInvolvedFilter { get; set; }

		public string ObservationLocationFilter { get; set; }

		public string ObservationShiftFilter { get; set; }

		public int? MaxObservationWitnessFilter { get; set; }
		public int? MinObservationWitnessFilter { get; set; }

		public string ObservationWintnessNameFilter { get; set; }

		public int? MaxObservationNotificationFilter { get; set; }
		public int? MinObservationNotificationFilter { get; set; }

		public string ActivitiesFilter { get; set; }

		public string EquipmentFilter { get; set; }

		public string WhatHappendFilter { get; set; }

		public int? MaxEquipSpecifiedFilter { get; set; }
		public int? MinEquipSpecifiedFilter { get; set; }

		public int? MaxEquipAvailableFilter { get; set; }
		public int? MinEquipAvailableFilter { get; set; }

		public int? MaxEquipUsedFilter { get; set; }
		public int? MinEquipUsedFilter { get; set; }

		public int? MaxIncidentNotifiedFilter { get; set; }
		public int? MinIncidentNotifiedFilter { get; set; }

		public string IncidentNotifiedNameFilter { get; set; }

		public int? MaxIncidentAnyWitnessFilter { get; set; }
		public int? MinIncidentAnyWitnessFilter { get; set; }

		public string IncidentWitnessNameFilter { get; set; }

		public int? MaxWeatherConditionFilter { get; set; }
		public int? MinWeatherConditionFilter { get; set; }

		public int? MaxPoliceCalledFilter { get; set; }
		public int? MinPoliceCalledFilter { get; set; }

		public string PoliceDescriptionFilter { get; set; }

		public string PossibleCauseFilter { get; set; }

		public string PossibleActionFilter { get; set; }


		 public string UserNameFilter { get; set; }

		 		 public string IncidentCategoryCategoryNameFilter { get; set; }

		 		 public string IncidentSubCategoryNameFilter { get; set; }

		 		 public string UserName2Filter { get; set; }

		 		 public string UserName3Filter { get; set; }

		 		 public string IncidentAnalysisNameFilter { get; set; }

		 		 public string IncidentTreatmentNameFilter { get; set; }

		 		 public string UserName4Filter { get; set; }

		 		 public string OrganizationUnitDisplayNameFilter { get; set; }

		 		 public string IncidentUnsafeConditionNameFilter { get; set; }

		 		 public string IncidentUnsafePeopleNameFilter { get; set; }

		 		 public string IncidentPreventionNameFilter { get; set; }

		 
    }
}