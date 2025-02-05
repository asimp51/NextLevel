using GRC.Authorization.Users;
using GRC.Inpection;
using Abp.Organizations;
using System;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using System.Collections.Generic;

namespace GRC.Inspection
{
	[Table("Incidents")]
    public class Incident : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public virtual string AutoCode { get; set; }
        public virtual int? Priority { get; set; }
        public virtual bool IsRepeated { get; set; }
        public virtual int? FiveId { get; set; }

        public virtual string PersonalId { get; set; }

        public virtual int? Status { get; set; }
		
		public virtual DateTime? DueDate { get; set; }
        public virtual DateTime? ReportedDate { get; set; }

        public virtual DateTime? InvestigationDate { get; set; }
        public virtual long? OrganizationUnitId { get; set; }

        [ForeignKey("OrganizationUnitId")]
        public OrganizationUnit OrganizationUnitFk { get; set; }
        public virtual string IncidentName { get; set; }
		
		public virtual string IncidentDescription { get; set; }
		
		public virtual string NameReportedby { get; set; }
		
		public virtual string Location { get; set; }
		
		public virtual string Latitude { get; set; }
		
		public virtual string Longitude { get; set; }
		
		public virtual DateTime? IncidentDate { get; set; }
		
		public virtual string Shift { get; set; }
		
		public virtual bool IsEmployee { get; set; }
		
		public virtual string EmployeeName { get; set; }
		
		public virtual string DetailInformation { get; set; }
		
		public virtual string Site { get; set; }
		
		public virtual int? Classification { get; set; }


        public virtual int? IsSafe { get; set; }
		
		public virtual string ObservationSituation { get; set; }
		
		public virtual string ObservationInvolved { get; set; }
		
		public virtual string ObservationLocation { get; set; }
		
		public virtual string ObservationShift { get; set; }
		
		public virtual int? ObservationWitness { get; set; }
        public virtual int? ObservationCommunicated { get; set; }

        public virtual long? ObservationCommunicatedUserId { get; set; }
        public virtual string ObservationCommunicatedTo { get; set; }

        public virtual string ObservationWintnessName { get; set; }
		
		public virtual int? ObservationNotification { get; set; }
		
		public virtual string Activities { get; set; }
        public virtual string PositionEvidence { get; set; }

        public virtual string PartEvidence { get; set; }

        public virtual string PaperEvidence { get; set; }
        public virtual string PeopleEvidence { get; set; }


        public virtual string Equipment { get; set; }
		
		public virtual string WhatHappend { get; set; }
		
		public virtual int? EquipSpecified { get; set; }
		
		public virtual int? EquipAvailable { get; set; }
		
		public virtual int? EquipUsed { get; set; }
		
		public virtual int? IncidentNotified { get; set; }
		
		public virtual string IncidentNotifiedName { get; set; }
        public virtual string Conclusion { get; set; }

        public virtual string Comment { get; set; }

        public virtual int? IncidentAnyWitness { get; set; }
		
		public virtual string IncidentWitnessName { get; set; }
		
		public virtual int? WeatherCondition { get; set; }
		
		public virtual int? PoliceCalled { get; set; }
		
		public virtual string PoliceDescription { get; set; }
		
		public virtual string PossibleCause { get; set; }

        public virtual string PossibleAction { get; set; }
		

		public virtual long? Assignee { get; set; }
		
        [ForeignKey("Assignee")]
		public User AssigneeFk { get; set; }
		
		public virtual int? IncidentCategoryId { get; set; }
		
		
		public virtual int? IncidentSubCategoryId { get; set; }
		
		public virtual int? EventSubCategoryId { get; set; }
		public virtual int? EventCategoryId { get; set; }


		public virtual long? ReportedById { get; set; }
		
        [ForeignKey("ReportedById")]
		public User ReportedByFk { get; set; }
		
		public virtual long? EmployeeId { get; set; }
		
        [ForeignKey("EmployeeId")]
		public User EmployeeFk { get; set; }
		
		public virtual int? IncidentAnalysisId { get; set; }
		
        [ForeignKey("IncidentAnalysisId")]
		public IncidentAnalysis IncidentAnalysisFk { get; set; }
		
		public virtual int? IncidentTreatmentId { get; set; }
		
        [ForeignKey("IncidentTreatmentId")]
		public IncidentTreatment IncidentTreatmentFk { get; set; }
		
		public virtual long? AssaultUserId { get; set; }
		
        [ForeignKey("AssaultUserId")]
		public User AssaultUserFk { get; set; }
		
		public virtual long? AssaultDepartmentId { get; set; }
		
        [ForeignKey("AssaultDepartmentId")]
		public OrganizationUnit AssaultDepartmentFk { get; set; }
		
		public virtual int? IncidentUnsafeConditionId { get; set; }
		
        [ForeignKey("IncidentUnsafeConditionId")]
		public IncidentUnsafeCondition IncidentUnsafeConditionFk { get; set; }
		
		public virtual int? IncidentUnsafePeopleId { get; set; }
		
        [ForeignKey("IncidentUnsafePeopleId")]
		public IncidentUnsafePeople IncidentUnsafePeopleFk { get; set; }
		
		public virtual int? IncidentPreventionId { get; set; }
		
        [ForeignKey("IncidentPreventionId")]
		public IncidentPrevention IncidentPreventionFk { get; set; }

        public virtual string IncidentPreventionDescription { get; set; }

        public virtual List<IncidentResponce> IncidentResponces { get; set; }

        public virtual string UnsafeWorkplaceData { get; set; }

        public virtual string PreventionData { get; set; }

        public virtual string UnsafePracticeData { get; set; }

        public virtual string IncidentHarmData { get; set; }
        public virtual bool IsSubmit { get; set; }

        public virtual string SafetyMeasures { get; set; }

        public virtual string IncidentCollaborationData { get; set; }


        public virtual int? Reportable { get; set; }

        public virtual string ExternalOrganization { get; set; }

        public virtual string WhoNoified { get; set; }
        public virtual int? IncidentCrisisTeamId { get; set; }
        public virtual int? IncidentResponseTeamId { get; set; }
        public string FilePath { get; set; }
        public virtual string FileExtension { get; set; }

        public virtual string FileName { get; set; }

        public virtual int? FileSize { get; set; }

        public virtual DateTime? NotifiedDate { get; set; }

        public virtual int? PriorIncident { get; set; }
        public virtual string PriorIncidentDescription { get; set; }

        public virtual int? IncidentCondition { get; set; }
        public virtual string ResponseDescription { get; set; }


        public virtual int? IncidentRisk { get; set; }

        public virtual int? DirectCause { get; set; }

        public virtual int? RCA { get; set; }

        public virtual string RCADescription { get; set; }

        public virtual decimal? LWD { get; set; }

        public virtual int? IncidentCostId { get; set; }
        public virtual decimal? IncidentCost { get; set; }

        public virtual int? InvestigationRequired { get; set; }

        public virtual DateTime? TargetDate { get; set; }

        public virtual int? IncidentCalculatorId { get; set; }


        public virtual long? AssignedToId { get; set; }

        [ForeignKey("AssignedToId")]
        public User AssignedToFk { get; set; }


    }
}