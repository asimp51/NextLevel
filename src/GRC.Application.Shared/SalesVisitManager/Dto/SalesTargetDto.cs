using System;
using System.ComponentModel.DataAnnotations;
using Abp.Application.Services.Dto;
using GRC.SalesVisitManager;

namespace GRC.SalesVisitManager.Dto
{
    public class SalesTargetDto : EntityDto
    {
        public long? UserId { get; set; }

        public string UserName { get; set; }

        public int? SalesTeamId { get; set; }

        public string SalesTeamName { get; set; }

        public DateTime Period { get; set; }

        public string TargetType { get; set; } // Monthly, Quarterly, Yearly

        public int VisitTarget { get; set; }

        public int LeadTarget { get; set; }

        public decimal RevenueTarget { get; set; }

        public int? VisitAchieved { get; set; }

        public int? LeadAchieved { get; set; }

        public decimal? RevenueAchieved { get; set; }

        public double VisitAchievementRate { get; set; }

        public double LeadAchievementRate { get; set; }

        public double RevenueAchievementRate { get; set; }

        public string Status { get; set; } // Active, Completed, Cancelled

        public string Notes { get; set; }

        public DateTime CreationTime { get; set; }
    }
}