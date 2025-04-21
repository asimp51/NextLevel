using DevExpress.DataAccess.ObjectBinding;
using System.ComponentModel;
using GRC.Sessions.Dto;
using GRC.MRM.Dtos;
using System.Collections.Generic;

namespace GRC.Web.Areas.App.DataSources
{
    [DisplayName("MeetingNotification")]
    [HighlightedClass]
    public class MeetingNotificationDataSource
    {
        public ManagementReviewDto ManagementReview { get; set; }
        public List<ManagementReviewDto> ManagementReviews { get; set; }

        public string LTMeetingTypeMeetingTypeName { get; set; }

        public string OrganizationUnitDisplayName { get; set; }
        public string UserName { get; set; }

        public string LTMonitoringFrequencyFrequencyName { get; set; }
        public List<ManagementReviewAgendaDto> ManagementReviewAgendas { get; set; }
        public List<ManagementReviewParticipantDto> ManagementReviewParticipants { get; set; }


        public List<ManagementReviewAgendaDto> Agenda { get; set; }
        public List<UserLoginInfoDto> Participant { get; set; }
        public List<UserLoginInfoDto> Invitee { get; set; }

        public List<AgendaMinuteDto> Minutes { get; set; }
        public List<TodolistDto> Task { get; set; }
        public long? TenantId { get; set; }
        public long? UserId { get; set; }
    }
}
