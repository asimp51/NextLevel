using Abp.Domain.Repositories;
using Abp.Organizations;
using DevExpress.DataAccess.ObjectBinding;
using DocumentFormat.OpenXml.Spreadsheet;
using GRC.Authorization.Users;
using GRC.LookUps;
using GRC.MRM;
using GRC.MRM.Dtos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Linq;
using System.Linq.Dynamic.Core;
using GRC.Sessions.Dto;
using Abp.ObjectMapping;
using GRC.Web.Controllers;
using Microsoft.EntityFrameworkCore;
using GRC.RiskManagement.Dtos;
using DocumentFormat.OpenXml.Office2010.Excel;


namespace GRC.Web.Areas.App.DataSources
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

        //public int ManagementReviewId { get; set; }
        //public string Objective { get; set; }
        //public DateTime StartTime { get; set; }
        //public int AgendaId { get; set; }
        //public string MeetingAgenda { get; set; }
        //public int MinuteId { get; set; }
        //public string Notes { get; set; }
        //public DateTime EndTime { get; set; }
        //public int? TenantId { get; set; }

    }
}
