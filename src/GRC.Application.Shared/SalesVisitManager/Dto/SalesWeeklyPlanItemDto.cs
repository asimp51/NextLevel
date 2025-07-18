using System;
using System.ComponentModel.DataAnnotations;
using Abp.Application.Services.Dto;
using GRC.SalesVisitManager;

namespace GRC.SalesVisitManager.Dto
{
    public class SalesWeeklyPlanItemDto : EntityDto
    {
        public int SalesWeeklyPlanId { get; set; }

        [Required]
        public DateTime PlannedDate { get; set; }

        public DateTime? PlannedTime { get; set; }

        public int SalesCompanyId { get; set; }

        public string SalesCompanyName { get; set; }

        public string SalesAreaName { get; set; }

        [Required]
        public string VisitType { get; set; }

        public bool IsCompleted { get; set; }

        public int? SalesVisitId { get; set; }

        public string Notes { get; set; }

        public string DayOfWeek { get; set; }

        public string PlannedTimeText { get; set; }
    }
}