
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.MRM.Dtos
{
    public class CreateOrEditManagementReviewAgendaDto : EntityDto<int?>
    {

		public int ManagementReviewId { get; set; }
		
		
		public string MeetingAgenda { get; set; }
		
		
		public int? Progress { get; set; }
		
		

    }
}