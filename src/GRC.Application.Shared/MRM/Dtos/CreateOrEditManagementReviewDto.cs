
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GRC.MRM.Dtos
{
    public class CreateOrEditManagementReviewDto : EntityDto<int?>
    {

		public DateTime? MeetingDate { get; set; }
		
		
		public string MeetingLocation { get; set; }
		
		
		 public int MonitoringFrequencyId { get; set; }
		 
		 		 public int MeetingTypeId { get; set; }
		 
		 		 public long? DepartmentId { get; set; }
		

		

		public List<ManagementReviewAgendaDto> Agenda { get; set; }
		public List<int> Participant { get; set; }

	}
}