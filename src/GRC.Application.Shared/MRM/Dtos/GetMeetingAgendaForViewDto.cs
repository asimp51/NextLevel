namespace GRC.MRM.Dtos
{
    public class GetMeetingAgendaForViewDto
    {
		public MeetingAgendaDto MeetingAgenda { get; set; }

		public string LTMeetingTypeMeetingTypeName { get; set;}
        public int MeetingTypeId { get; set; }



    }
}