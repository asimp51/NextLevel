
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.MRM.Dtos
{
    public class CreateOrEditMeetingAgendaDto : EntityDto<int?>
    {

		[StringLength(MeetingAgendaConsts.MaxMeetingAgendaLength, MinimumLength = MeetingAgendaConsts.MinMeetingAgendaLength)]
		public string MeetingAgenda { get; set; }
		
		
		 public int LTMeetingTypeId { get; set; }
		 
		 
    }
}