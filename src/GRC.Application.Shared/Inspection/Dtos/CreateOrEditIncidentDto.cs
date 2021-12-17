
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inspection.Dtos
{
    public class CreateOrEditIncidentDto : EntityDto<int?>
    {

		public int Priority { get; set; }
		
		
		public int Status { get; set; }
		
		
		public DateTime DueDate { get; set; }
		
		
		[Required]
		public string IncidentName { get; set; }
		
		
		public string IncidentDescription { get; set; }
		
		
		public string NameReportedby { get; set; }
		
		
		public string Location { get; set; }
		
		
		public string Latitude { get; set; }
		
		
		public string Longitude { get; set; }
		
		
		public DateTime? IncidentDate { get; set; }
		
		
		public string Shift { get; set; }
		
		
		public bool IsEmployee { get; set; }
		
		
		public string EmployeeName { get; set; }
		
		
		public string DetailInformation { get; set; }
		
		
		 public long Assignee { get; set; }
		 
		 		 public int IncidentCategoryId { get; set; }
		 
		 		 public int? IncidentSubCategoryId { get; set; }
		 
		 		 public long? ReportedById { get; set; }
		 
		 		 public long? EmployeeId { get; set; }
		 
		 		 public int? IncidentAnalysisId { get; set; }
		 
		 		 public int? IncidentTreatmentId { get; set; }
		 
		 
    }
}