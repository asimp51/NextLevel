using Abp.Application.Services.Dto;
using System;

namespace GRC.MRM.Dtos
{
    public class GetAllMeetingAgendasForExcelInput
    {
		public string Filter { get; set; }

		public string MeetingAgendaFilter { get; set; }


		 public string LTMeetingTypeMeetingTypeNameFilter { get; set; }

		 
    }
}