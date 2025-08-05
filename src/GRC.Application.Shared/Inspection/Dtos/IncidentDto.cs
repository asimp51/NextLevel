
using System;
using Abp.Application.Services.Dto;

namespace GRC.Inspection.Dtos
{
    public class IncidentDto : AuditedEntityDto
    {
        public int? TenantId { get; set; }

        public int? Priority { get; set; }
		public  string AutoCode { get; set; }

		public int? Status { get; set; }
        public  long? OrganizationUnitId { get; set; }

        public DateTime? DueDate { get; set; }

		public string IncidentName { get; set; }
        public string Category { get; set; }

        public string IncidentDescription { get; set; }

		public string NameReportedby { get; set; }

		public string Location { get; set; }

		public string Latitude { get; set; }

		public string Longitude { get; set; }
        public DateTime? ReportedDate { get; set; }

        public DateTime? IncidentDate { get; set; }

		public string Shift { get; set; }

		public bool IsEmployee { get; set; }

		public string EmployeeName { get; set; }

		public string DetailInformation { get; set; }

		public string Site { get; set; }

		public int? Classification { get; set; }

		public int? IsSafe { get; set; }
        public virtual bool IsSubmit { get; set; }

        public string ObservationSituation { get; set; }

		public string ObservationInvolved { get; set; }

		public string ObservationLocation { get; set; }

		public string ObservationShift { get; set; }

		public int? ObservationWitness { get; set; }

		public string ObservationWintnessName { get; set; }

		public int? ObservationNotification { get; set; }

		public string Activities { get; set; }

		public string Equipment { get; set; }

		public string WhatHappend { get; set; }

		public int? EquipSpecified { get; set; }

		public int? EquipAvailable { get; set; }

		public int? EquipUsed { get; set; }

		public int? IncidentNotified { get; set; }

		public string IncidentNotifiedName { get; set; }

		public int? IncidentAnyWitness { get; set; }

		public string IncidentWitnessName { get; set; }

		public int? WeatherCondition { get; set; }

		public int? PoliceCalled { get; set; }

		public string PoliceDescription { get; set; }

		public string PossibleCause { get; set; }

		public string PossibleAction { get; set; }


		 public long? Assignee { get; set; }

		 		 public int? IncidentCategoryId { get; set; }

		 		 public int? IncidentSubCategoryId { get; set; }

		 		 public long? ReportedById { get; set; }

		 		 public long? EmployeeId { get; set; }

		 		 public int? IncidentAnalysisId { get; set; }

		 		 public int? IncidentTreatmentId { get; set; }

		 		 public long? AssaultUserId { get; set; }

		 		 public long? AssaultDepartmentId { get; set; }

		 		 public int? IncidentUnsafeConditionId { get; set; }

		 		 public int? IncidentUnsafePeopleId { get; set; }
        public virtual string PositionEvidence { get; set; }

        public virtual string PartEvidence { get; set; }

        public virtual string PaperEvidence { get; set; }
        public virtual string PeopleEvidence { get; set; }

        public int? IncidentPreventionId { get; set; }

		public int? Reportable { get; set; }
        public virtual string PreventionData { get; set; }

        public virtual string IncidentHarmData { get; set; }
        public virtual string SafetyMeasures { get; set; }
        public virtual string ExternalOrganization { get; set; }

        public virtual string UnsafeWorkplaceData { get; set; }


        public virtual string UnsafePracticeData { get; set; }
        public virtual DateTime? NotifiedDate { get; set; }
        public virtual string WhoNoified { get; set; }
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
        public virtual string Conclusion { get; set; }

        public virtual string Comment { get; set; }
        public virtual int? PriorIncident { get; set; }
        public int? ObservationCommunicated { get; set; }
        public virtual string ObservationCommunicatedTo { get; set; }

        
    }
}