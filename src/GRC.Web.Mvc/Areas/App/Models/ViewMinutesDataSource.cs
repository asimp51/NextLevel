using GRC.MRM.Dtos;
using GRC.Sessions.Dto;
using System.Collections.Generic;

namespace GRC.Web.Areas.App.Models
{
    public class ViewMinutesDataSource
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
        public GetCurrentLoginInformationsOutput LoginInformations { get; set; }

        public string GetLogoUrl(string appPath, string logoSkin)
        {
            if (LoginInformations?.Tenant?.LogoId == null)
            {
                return appPath + $"Common/Images/thinkproxlogo.png";
            }

            //id parameter is used to prevent caching only.
            return appPath + "TenantCustomization/GetLogo?tenantId=" + LoginInformations?.Tenant?.Id;
        }

    }
}
