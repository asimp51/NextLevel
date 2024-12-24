using Abp.Organizations;
using GRC.LookUps;
using GRC.MRM;
using GRC.MRM.Dtos;
using GRC.Sessions.Dto;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace GRC.Web.Areas.App.Models
{
    public class ViewMinutesDataSource
    {
        public int ManagementReviewId { get; set; }
        public string Objective { get; set; }
        public DateTime StartTime { get; set; }
        public int AgendaId { get; set; }
        public string MeetingAgenda { get; set; }
        public int MinuteId { get; set; }
        public string Notes { get; set; }
        public DateTime EndTime { get; set; }
        public int? TenantId { get; set; }

    }
}
