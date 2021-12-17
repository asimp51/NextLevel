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


		 public string UserNameFilter { get; set; }

		 		 public string IncidentCategoryCategoryNameFilter { get; set; }

		 		 public string IncidentSubCategoryNameFilter { get; set; }

		 		 public string UserName2Filter { get; set; }

		 		 public string UserName3Filter { get; set; }

		 		 public string IncidentAnalysisNameFilter { get; set; }

		 		 public string IncidentTreatmentNameFilter { get; set; }

		 
    }
}