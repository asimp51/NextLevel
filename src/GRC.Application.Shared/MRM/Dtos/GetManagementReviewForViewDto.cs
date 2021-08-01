using System.Collections.Generic;

namespace GRC.MRM.Dtos
{
    public class GetManagementReviewForViewDto
    {
		public ManagementReviewDto ManagementReview { get; set; }

		public string LTMeetingTypeMeetingTypeName { get; set;}

		public string OrganizationUnitDisplayName { get; set;}

		public string LTMonitoringFrequencyFrequencyName { get; set;}

        public List<ManagementReviewAgendaDto> Agenda { get; set; }
        public List<MeetingAttendeeDto> Participant { get; set; }
        public List<AgendaMinuteDto> Minutes { get; set; }
        public List<AgendaTaskDto> Task { get; set; }

       

    }
}