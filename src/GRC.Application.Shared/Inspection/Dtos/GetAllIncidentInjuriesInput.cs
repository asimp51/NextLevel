using Abp.Application.Services.Dto;
using System;

namespace GRC.Inspection.Dtos
{
    public class GetAllIncidentInjuriesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string EmployeeNameFilter { get; set; }

		public int? MaxSexFilter { get; set; }
		public int? MinSexFilter { get; set; }

		public int? MaxAgeFilter { get; set; }
		public int? MinAgeFilter { get; set; }

		public string OrganizationnameFilter { get; set; }

		public string DescriptionFilter { get; set; }


		 public string UserNameFilter { get; set; }

		 		 public string OrganizationUnitDisplayNameFilter { get; set; }

		 		 public string LTDesignationDesignationTitleFilter { get; set; }

		 		 public string BodyPartBodyNameFilter { get; set; }

		 		 public string InjuryNatureInjuryNatureNameFilter { get; set; }

		 		 public string IncidentTreatmentNameFilter { get; set; }

		 		 public string InjuryClassificationNameFilter { get; set; }

		 		 public string IncidentIncidentNameFilter { get; set; }

		 
    }
}