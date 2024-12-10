using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using GRC.TrainingManagement.Dtos;
using System.Collections.Generic;
using GRC.Authorization.Users.Dto;
using GRC.DocumentControl.Dtos;

namespace GRC.Inspection.Dtos
{
    public class GetIncidentForEditOutput
    {
		public CreateOrEditIncidentDto Incident { get; set; }
        public CreateOrEditIncidentDto1 Incident1 { get; set; }
        public List<PeopleEvidence> PeopleEvidence { get; set; }

        public CreateOrEditIncidentResponceDto IncidentResponce { get; set; }
        public List<IncidentFileDto> MyFiles { get; set; } = new List<IncidentFileDto>();

		public List<UserEditDto> Involved { get; set; } = new List<UserEditDto>();
		public List<DocumentManagementUserLookupTableDto> Approver { get; set; } = new List<DocumentManagementUserLookupTableDto>();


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


    }
}