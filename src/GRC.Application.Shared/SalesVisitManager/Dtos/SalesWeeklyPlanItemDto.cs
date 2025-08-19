using System;
using Abp.Application.Services.Dto;

namespace GRC.SalesVisitManager.Dtos
{
    public class SalesWeeklyPlanItemDto : EntityDto
    {
        public DateTime? PlannedDate { get; set; }

        public DateTime? PlannedTime { get; set; }

        public int? VisitType { get; set; }

        public bool IsCompleted { get; set; }

        public string Notes { get; set; }

        public int? SalesVisitId { get; set; }

        public int? SalesWeeklyPlanId { get; set; }

        public int? SalesCompanyId { get; set; }

    }
}