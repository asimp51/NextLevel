using GRC.Inspection.Dtos;
using System.Collections.Generic;


using Abp.Extensions;
using Microsoft.AspNetCore.Mvc.Rendering;
using GRC.MRM.Dtos;
using GRC.Authorization.Users.Dto;
using GRC.DocumentControl.Dtos;

namespace GRC.Web.Areas.App.Models.Incidents
{
    public class CreateOrEditIncidentViewModel
    {
       public CreateOrEditIncidentDto Incident { get; set; }
        public CreateOrEditIncidentResponceDto IncidentResponce { get; set; }
        public List<IncidentFileDto> MyFiles { get; set; } = new List<IncidentFileDto>();
        public List<UserEditDto> Involved { get; set; }
        public List<DocumentManagementUserLookupTableDto> Approver { get; set; }
        public List<PeopleEvidence> PeopleEvidence { get; set; }

        public string UserName { get; set;}

		public string IncidentCategoryCategoryName { get; set;}

		public string IncidentSubCategoryName { get; set;}

		public string UserName2 { get; set;}

		public string UserName3 { get; set;}

		public string IncidentAnalysisName { get; set;}

		public string IncidentTreatmentName { get; set;}

		public string UserName4 { get; set;}

		public string OrganizationUnitDisplayName { get; set;}

		public string IncidentUnsafeConditionName { get; set;}

		public string IncidentUnsafePeopleName { get; set;}

		public string IncidentPreventionName { get; set;}

		public IEnumerable<Employee> IncidentUserList { get; set; }
		public List<IncidentUserLookupTableDto1> IncidentUserReportList { get; set; }


		public List<IncidentUserLookupTableDto> IncidentHarm = new List<IncidentUserLookupTableDto>
{
	new IncidentUserLookupTableDto{ DisplayName = "Fatality/ Death", Id=1 },
	new IncidentUserLookupTableDto{ DisplayName = "Major Injury", Id=2 },
	new IncidentUserLookupTableDto{ DisplayName = "Minor Injury ", Id=3 },
	new IncidentUserLookupTableDto{ DisplayName = "Illness", Id=4 },
	new IncidentUserLookupTableDto{ DisplayName = "Major structural failure or collapse", Id=5 },
	new IncidentUserLookupTableDto{ DisplayName = "Property, material, or equipment Damage", Id=6 },
	new IncidentUserLookupTableDto{ DisplayName = "Environmental Impact", Id=7 },
	new IncidentUserLookupTableDto{ DisplayName = "Reputational Damage", Id=8 },
   // new IncidentUserLookupTableDto{ DisplayName = "Vehicle Accident", Id=9 },
   // new IncidentUserLookupTableDto{ DisplayName = "Other", Id= 10},

};

        public string[] HarmList { get; set; }
        public List<IncidentIncidentCategoryLookupTableDto> IncidentIncidentCategoryList { get; set;}

public List<IncidentIncidentSubCategoryLookupTableDto> IncidentIncidentSubCategoryList { get; set;}

public List<IncidentIncidentAnalysisLookupTableDto> IncidentIncidentAnalysisList { get; set;}

public List<IncidentIncidentTreatmentLookupTableDto> IncidentIncidentTreatmentList { get; set;}

public IEnumerable<SelectListItem> IncidentOrganizationUnitList { get; set;}

        public List<IncidentIncidentUnsafeConditionLookupTableDto> IncidentPossibleCauseList { get; set; }
        public string[] PossibleCauseList { get; set; }
        public List<IncidentIncidentUnsafeConditionLookupTableDto> IncidentIncidentUnsafeConditionList { get; set;}
        public string[] UnsafeConditionList { get; set; }
        public List<IncidentIncidentUnsafePeopleLookupTableDto> IncidentIncidentUnsafePeopleList { get; set;}
        public string[] UnsafePeopleList { get; set; }
        public string[] IncidentNotifiedNameList { get; set; }

        public string[] IncidentWitnessNameList { get; set; }

        public string[] WhoNoifiedList { get; set; }
        public string[] ObservationInvolvedList { get; set; }

        public string[] ObservationWintnessList { get; set; }

        public string[] ObservationCommunicatedToList { get; set; }

        public List<IncidentIncidentPreventionLookupTableDto> IncidentIncidentPreventionList { get; set;}
        public string[] PreventionList { get; set; }

        public List<IncidentIncidentUnsafeConditionLookupTableDto> IncidentWeatherConditionList { get; set; }


		public bool IsEditMode => Incident.Id.HasValue;
    }
}