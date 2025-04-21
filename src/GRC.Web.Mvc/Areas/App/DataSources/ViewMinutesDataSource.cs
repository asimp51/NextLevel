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
    [DisplayName("ViewMinutes")]
    [HighlightedClass]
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
        public long? TenantId { get; set; }
        public long? UserId { get; set; }
    }
}
