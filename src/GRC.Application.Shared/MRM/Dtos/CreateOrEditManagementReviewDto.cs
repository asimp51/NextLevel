
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GRC.MRM.Dtos
{
    public class CreateOrEditManagementReviewDto : EntityDto<int?>
    {

		public DateTime StartTime { get; set; }
		
		
		public string MeetingLocation { get; set; }
		
		
		public DateTime EndTime { get; set; }
		
		
		public bool IsNotify { get; set; }
		
		
		public bool IsCompleted { get; set; }
		
		
		public DateTime? NotificationDate { get; set; }
		
		
		public DateTime? CompletedDate { get; set; }
		
		
		public bool IsCommunicated { get; set; }
		
		
		public int Progress { get; set; }
		
		
		public int Status { get; set; }
		
		
		public int ReminderTime { get; set; }
		
		
		 public int MeetingTypeId { get; set; }
		 
		 		 public long? OrganizationUnitId { get; set; }
		 
		 		 public int MonitoringFrequencyId { get; set; }

		public List<ManagementReviewAgendaDto> Agenda { get; set; }
		public List<int> Participant { get; set; }


		

		public string StartTimeS { get; set; }


		public string EndTimeS { get; set; }

		

	}
}