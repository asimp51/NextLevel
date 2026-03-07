using System;
using System.Collections.Generic;

namespace GRC.SalesVisitManager.Dtos
{
    public class SaveWeeklyPlanItemsInput
    {
        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public int? PlanId { get; set; }

        public int? SalesTeamId { get; set; }

        public string PlanName { get; set; }

        public string Notes { get; set; }

        public string FilterContext { get; set; }

        public List<WeeklyPlanItemInput> Items { get; set; }
    }

    public class WeeklyPlanItemInput
    {
        public int? SalesCompanyId { get; set; }

        public DateTime PlannedDate { get; set; }

        public string PlannedTime { get; set; }

        public string Notes { get; set; }

        public bool IsUnplanned { get; set; }
    }
}
