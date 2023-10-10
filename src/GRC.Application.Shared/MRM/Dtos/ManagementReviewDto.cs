
using System;
using Abp.Application.Services.Dto;

namespace GRC.MRM.Dtos
{
    public class ManagementReviewDto : AuditedEntityDto
    {
		public DateTime StartTime { get; set; }
		public  string Objective { get; set; }
		public  string AutoCode { get; set; }

		public string MeetingLocation { get; set; }

		public DateTime EndTime { get; set; }

		public bool IsNotify { get; set; }

		public bool IsCompleted { get; set; }
		public virtual DateTime? NotificationDate { get; set; }
		public DateTime? CompletedDate { get; set; }

		public bool IsCommunicated { get; set; }

		public int Progress { get; set; }

		public int Status { get; set; }

		public int ReminderTime { get; set; }


		 public int MeetingTypeId { get; set; }

		 		 public long? OrganizationUnitId { get; set; }
		public string MeetingType { get; set; }

		public string OrganizationUnit { get; set; }

		public int? LTMonitoringFrequencyId { get; set; }

		 
    }
}