using System;
using System.ComponentModel.DataAnnotations;
using Abp.Application.Services.Dto;
using GRC.SalesVisitManager;

namespace GRC.SalesVisitManager.Dto
{
    public class SalesTargetDto : EntityDto
    {
        public int? SalesUserId { get; set; }

        public string SalesUserName { get; set; }

        public int? SalesTeamId { get; set; }

        public string SalesTeamName { get; set; }

        public int WeeklyVisitTarget { get; set; }

        public int DailyVisitTarget { get; set; }

        public int NewVisitRatio { get; set; }

        public int SuccessRateTarget { get; set; }

        public DateTime EffectiveDate { get; set; }

        public bool IsActive { get; set; }
    }
}