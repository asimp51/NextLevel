
using System;
using System.Collections.Generic;
using Abp.Application.Services.Dto;
using GRC.Sessions.Dto;

namespace GRC.MRM.Dtos
{
    public class ManagementReviewDto : AuditedEntityDto
    {
		public DateTime StartTime { get; set; }
		public  string Objective { get; set; }
		public  string AutoCode { get; set; }
        public long? TenantId { get; set; }
        public string MeetingLocation { get; set; }

		public DateTime EndTime { get; set; }

		public bool IsNotify { get; set; }
        public virtual string Duration { get; set; }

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

        public string CompanyName { get; set; }


    }


    public class ReportManagementReviewDto : AuditedEntityDto
    {
        public DateTime StartTime { get; set; }
        public string Objective { get; set; }
      
        public string MeetingLocation { get; set; }

        public DateTime EndTime { get; set; }

        public string MeetingType { get; set; }

        public string OrganizationUnit { get; set; }


        public List<ManagementReviewAgendaDto> Agenda { get; set; }
        public List<UserLoginInfoDto> Participants { get; set; }
        public List<UserLoginInfoDto> Inviteess { get; set; }


    }

}