using GRC.MRM.Dtos;
using GRC.ObjectiveManagement.Dtos;
using System.Collections.Generic;

namespace GRC.Web.Areas.App.Models.Objectives
{
    public class ComprehensiveReportViewModel
    {
        // Hierarchical Strategy Data
        public List<DashboardStrategyDto> Strategies { get; set; } = new List<DashboardStrategyDto>();

        // Chart Data (serialized JSON)
        public string DepartmentCountsJson { get; set; }
        public string DepartmentLabelsJson { get; set; }
        public string LevelCountsJson { get; set; }
        public string LevelLabelsJson { get; set; }

        // Summary KPIs
        public int TotalObjectives { get; set; }
        public int CompletedCount { get; set; }
        public int OnTrackCount { get; set; }
        public int AtRiskCount { get; set; }
        public int OverdueCount { get; set; }
        public decimal AverageProgress { get; set; }
        public decimal TotalBudget { get; set; }

        // Status Breakdown
        public int PendingCount { get; set; }
        public int InProgressCount { get; set; }
        public int NotStartedCount { get; set; }

        // All Objectives for Table
        public List<GetObjectiveForViewDto> AllObjectives { get; set; } = new List<GetObjectiveForViewDto>();

        // Hierarchy JSON for Tree
        public string HierarchyJson { get; set; }

        // Timeline Data for Gantt
        public string TimelineJson { get; set; }
    }
}
