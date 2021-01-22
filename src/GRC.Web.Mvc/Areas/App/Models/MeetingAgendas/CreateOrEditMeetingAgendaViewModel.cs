using GRC.MRM.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.MeetingAgendas
{
    public class CreateOrEditMeetingAgendaViewModel
    {
       public CreateOrEditMeetingAgendaDto MeetingAgenda { get; set; }

	   		public string LTMeetingTypeMeetingTypeName { get; set;}

        public List<CreateOrEditMeetingAgendaDto> MeetingAgendaList { get; set; }

        public List<MeetingAgendaLTMeetingTypeLookupTableDto> MeetingAgendaLTMeetingTypeList { get; set;}


	   public bool IsEditMode => MeetingAgenda.Id.HasValue;
    }
}