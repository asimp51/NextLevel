using Abp.Application.Services.Dto;
using GRC.Authorization.Users.Dto;
using GRC.DocumentControl.Dtos;
using GRC.MRM.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace GRC.Inspection.Dtos
{
    public class IncidentReportViewDto
    {
        public IncidentDto Incident { get; set; }
        public List<IncidentInjuryDto> IncidentInjury { get; set; }
        public List<IncidentFileDto> MyFiles { get; set; } = new List<IncidentFileDto>();
        public List<UserEditDto> Involved { get; set; }
        public List<DocumentManagementUserLookupTableDto> Approver { get; set; } = new List<DocumentManagementUserLookupTableDto>();
        public List<TodolistTaskIncidentDto> Task { get; set; }

        public string UserName { get; set; }

        public bool IsReviewer { get; set; }
        public string IncidentCategoryCategoryName { get; set; }

        public string IncidentSubCategoryName { get; set; }

        public string UserName2 { get; set; }

        public string UserName3 { get; set; }

        public string IncidentAnalysisName { get; set; }

        public string IncidentTreatmentName { get; set; }

        public string UserName4 { get; set; }
        //  public int TaskCount { get; set; }
        public virtual bool IsTask { get; set; }
        public virtual bool TaskCount { get; set; }

        public string OrganizationUnitDisplayName { get; set; }
        public string ClassificationName { get; set; }

        public string IncidentUnsafeConditionName { get; set; }

        public string IncidentUnsafePeopleName { get; set; }

        public string IncidentPreventionName { get; set; }

        public string IncidentPreventionData { get; set; }

        public string IncidentHarmDataName { get; set; }
        public string WeatherConditionName { get; set; }
        public string InjuryDesignation { get; set; }
        public string InjuryDepartment { get; set; }
        public virtual string InjuryNatureDataName { get; set; }

        public virtual string IncidentTreatmentDataName { get; set; }
        public string InjuryClassificationName { get; set; }
        public virtual string BodyPartDataName { get; set; }
        public virtual string UnsafeWorkplaceDataNames { get; set; }
        public virtual string UnsafePracticeDataNames { get; set; }
        public List<CreateOrEditIncidentVehicleDto> Transport { get; set; }
        public int IncidentInjuryCount { get; set; }

        public int TransportCount { get; set; }
        public virtual string NotifiedUserName1 { get; set; }
        public virtual string NotifiedUserName2 { get; set; }
        public virtual string NotifiedUserName3 { get; set; }
        public virtual string NotifiedUserName4 { get; set; }
        public virtual string NotifiedUserName5 { get; set; }
        public virtual string NotifiedUserName6 { get; set; }
        public virtual string NotifiedUserName7 { get; set; }
        public virtual long? NotifiedUserNameId1 { get; set; }
        public virtual long? NotifiedUserNameId2 { get; set; }
        public virtual long? NotifiedUserNameId3 { get; set; }
        public virtual long? NotifiedUserNameId4 { get; set; }
        public virtual long? NotifiedUserNameId5 { get; set; }
        public virtual long? NotifiedUserNameId6 { get; set; }
        public virtual long? NotifiedUserNameId7 { get; set; }
        public virtual long? DepartmentId1 { get; set; }
        public virtual string DepartmentName1 { get; set; }
        public virtual int? DesignationId1 { get; set; }
        public virtual string DesignationName1 { get; set; }
        //
        public virtual long? DepartmentId2 { get; set; }
        public virtual string DepartmentName2 { get; set; }
        public virtual int? DesignationId2 { get; set; }
        public virtual string DesignationName2 { get; set; }
        //
        public virtual long? DepartmentId3 { get; set; }
        public virtual string DepartmentName3 { get; set; }
        public virtual int? DesignationId3 { get; set; }
        public virtual string DesignationName3 { get; set; }
        //   
        public virtual long? DepartmentId4 { get; set; }
        public virtual string DepartmentName4 { get; set; }
        public virtual int? DesignationId4 { get; set; }
        public virtual string DesignationName4 { get; set; }
        //
        public virtual long? DepartmentId5 { get; set; }
        public virtual string DepartmentName5 { get; set; }
        public virtual int? DesignationId5 { get; set; }
        public virtual string DesignationName5 { get; set; }
        //
        public virtual long? DepartmentId6 { get; set; }
        public virtual string DepartmentName6 { get; set; }
        public virtual int? DesignationId6 { get; set; }
        public virtual string DesignationName6 { get; set; }
        public virtual string MapURL { get; set; }

        public virtual long? DepartmentId7 { get; set; }
        public virtual string DepartmentName7 { get; set; }
        public virtual int? DesignationId7 { get; set; }
        public virtual string DesignationName7 { get; set; }
        //witness
        public virtual string WitnessUserName1 { get; set; }
        public virtual string WitnessUserName2 { get; set; }
        public virtual string WitnessUserName3 { get; set; }
        public virtual string WitnessUserName4 { get; set; }
        public virtual string WitnessUserName5 { get; set; }
        public virtual long? WitnessUserNameId1 { get; set; }
        public virtual long? WitnessUserNameId2 { get; set; }
        public virtual long? WitnessUserNameId3 { get; set; }
        public virtual long? WitnessUserNameId4 { get; set; }
        public virtual long? WitnessUserNameId5 { get; set; }

        public virtual long? WitnessDepartmentId1 { get; set; }
        public virtual string WitnessDepartment1 { get; set; }
        public virtual int? WitnessDesignationId1 { get; set; }
        public virtual string WitnessDesignationName1 { get; set; }
        //
        public virtual long? WitnessDepartmentId2 { get; set; }
        public virtual string WitnessDepartment2 { get; set; }
        public virtual int? WitnessDesignationId2 { get; set; }
        public virtual string WitnessDesignationName2 { get; set; }
        //
        public virtual long? WitnessDepartmentId3 { get; set; }
        public virtual string WitnessDepartment3 { get; set; }
        public virtual int? WitnessDesignationId3 { get; set; }
        public virtual string WitnessDesignationName3 { get; set; }
        //   
        public virtual long? WitnessDepartmentId4 { get; set; }
        public virtual string WitnessDepartment4 { get; set; }
        public virtual int? WitnessDesignationId4 { get; set; }
        public virtual string WitnessDesignationName4 { get; set; }
        //
        public virtual long? WitnessDepartmentId5 { get; set; }
        public virtual string WitnessDepartment5 { get; set; }
        public virtual int? WitnessDesignationId5 { get; set; }
        public virtual string WitnessDesignationName5 { get; set; }
        public long? TenantId { get; set; }
        public long? UserId { get; set; }
        public int? IncidentHarmDataMajorInjury { get; set; }
        public int? IncidentHarmDataMinorInjury { get; set; }
        public List<InvestigationEvidence> Evidence { get; set; }
        public virtual int? InvestigationRequiredVisible { get; set; }
        public virtual string ObservationInvolvedDataNames { get; set; }
        public virtual string ObservationWitnessDataNames { get; set; }

        public virtual string ObservationCommunicationDataNames { get; set; }

    }
    public class InvestigationEvidence
    {
        public string Name { get; set; }
        public string Statement { get; set; }
    }
    public class DepartmentIncidentCount
    {
        public string Department { get; set; }
        public int Count { get; set; }
    }
}
