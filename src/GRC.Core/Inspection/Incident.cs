using GRC.Authorization.Users;
using GRC.Inspection;
using GRC.Inspection;
using GRC.Authorization.Users;
using GRC.Authorization.Users;
using GRC.Inpection;
using GRC.Inspection;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.Inspection
{
	[Table("Incidents")]
    public class Incident : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual int Priority { get; set; }
		
		public virtual int Status { get; set; }
		
		public virtual DateTime DueDate { get; set; }
		
		[Required]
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
		

		public virtual long Assignee { get; set; }
		
        [ForeignKey("Assignee")]
		public User AssigneeFk { get; set; }
		
		public virtual int IncidentCategoryId { get; set; }
		
        [ForeignKey("IncidentCategoryId")]
		public IncidentCategory IncidentCategoryFk { get; set; }
		
		public virtual int? IncidentSubCategoryId { get; set; }
		
        [ForeignKey("IncidentSubCategoryId")]
		public IncidentSubCategory IncidentSubCategoryFk { get; set; }
		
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
		
    }
}