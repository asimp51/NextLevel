
using System;
using Abp.Application.Services.Dto;

namespace GRC.Inspection.Dtos
{
    public class IncidentDto : EntityDto
    {
		public int Priority { get; set; }

		public int Status { get; set; }

		public DateTime DueDate { get; set; }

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