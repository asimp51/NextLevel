using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Abp.Application.Services.Dto;
using GRC.SalesVisitManager;

namespace GRC.SalesVisitManager.Dto
{
    public class SalesWeeklyPlanDto : EntityDto
    {
        [Required]
        public DateTime WeekStartDate { get; set; }

        public DateTime WeekEndDate { get; set; }

        public long UserId { get; set; }

        public string UserName { get; set; }

        public int DailyVisitTarget { get; set; }

        public int NewVisitRatio { get; set; }

        public bool OptimizeRoute { get; set; }

        public string Status { get; set; }

        public string Notes { get; set; }

        public List<SalesWeeklyPlanItemDto> PlanItems { get; set; }

        public int TotalPlannedVisits { get; set; }

        public int CompletedVisits { get; set; }

        public int CompletionPercentage { get; set; }

        public DateTime CreationTime { get; set; }

        public SalesWeeklyPlanDto()
        {
            PlanItems = new List<SalesWeeklyPlanItemDto>();
        }
    }
}