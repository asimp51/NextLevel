using GRC.Authorization.Users;
using GRC.Inspection;
using GRC.Inspection;
using GRC.Authorization.Users;
using GRC.Authorization.Users;
using GRC.Inpection;
using GRC.Inspection;
using GRC.Authorization.Users;
using Abp.Organizations;
using GRC.Inspection;
using GRC.Inspection;
using GRC.Inspection;
using System;
using System.ComponentModel.DataAnnotations;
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

		public virtual string IncidentCode { get; set; }

		public virtual int? Priority { get; set; }
		
		public virtual int? Status { get; set; }
		
		public virtual DateTime? DueDate { get; set; }
		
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
		
		public virtual string ObservationWintnessName { get; set; }
		
		public virtual int? ObservationNotification { get; set; }
		
		public virtual string Activities { get; set; }
		
		public virtual string Equipment { get; set; }
		
		public virtual string WhatHappend { get; set; }
		
		public virtual int? EquipSpecified { get; set; }
		
		public virtual int? EquipAvailable { get; set; }
		
		public virtual int? EquipUsed { get; set; }
		
		public virtual int? IncidentNotified { get; set; }
		
		public virtual string IncidentNotifiedName { get; set; }
		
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
		
        [ForeignKey("IncidentCategoryId")]
		public IncidentCategory IncidentCategoryFk { get; set; }
		
		public virtual int? IncidentSubCategoryId { get; set; }
		
        [ForeignKey("IncidentSubCategoryId")]
		public IncidentSubCategory IncidentSubCategoryFk { get; set; }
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
		public virtual List<IncidentResponce> IncidentResponces { get; set; }


	}
}