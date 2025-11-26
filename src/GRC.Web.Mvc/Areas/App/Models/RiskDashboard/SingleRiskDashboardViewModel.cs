using System.Collections.Generic;
using GRC.RiskManagement.Dtos;
using GRC.MRM.Dtos;

namespace GRC.Web.Areas.App.Models.RiskDashboard
{
    /// <summary>
    /// Enhanced view model for single risk detail dashboard
    /// Includes counts, charts, gauges, and task data
    /// </summary>
    public class SingleRiskDashboardViewModel
    {
        // ==================== Risk Basic Info ====================
        public RiskHazardDto RiskHazard { get; set; }
        public string RiskTypeName { get; set; }
        public string RiskActivityName { get; set; }

        // ==================== Heat Map ViewComponent Parameters ====================
        /// <summary>
        /// Risk ID for RiskMatrixTool ViewComponent
        /// </summary>
        public int RiskId { get; set; }

        /// <summary>
        /// Risk auto code for RiskMatrixTool ViewComponent
        /// </summary>
        public string RiskCode { get; set; }

        /// <summary>
        /// Risk matrix tool ID for RiskMatrixTool ViewComponent
        /// </summary>
        public int? RiskMatrixToolId { get; set; }

        // ==================== KPI Counts ====================
        /// <summary>
        /// Total activities in this risk type
        /// </summary>
        public int TotalActivitiesCount { get; set; }

        /// <summary>
        /// Total hazards in this activity
        /// </summary>
        public int TotalHazardsCount { get; set; }

        /// <summary>
        /// Total controls for this risk
        /// </summary>
        public int TotalControlsCount { get; set; }

        /// <summary>
        /// Total tasks linked to this risk
        /// </summary>
        public int TotalTasksCount { get; set; }

        /// <summary>
        /// Completed tasks count
        /// </summary>
        public int CompletedTasksCount { get; set; }

        /// <summary>
        /// Pending tasks count
        /// </summary>
        public int PendingTasksCount { get; set; }

        // ==================== Related Data ====================
        public List<RiskHazardDto> RelatedHazardsInActivity { get; set; }
        public List<RiskActivityDto> RelatedActivities { get; set; }

        // ==================== Controls & Mitigation ====================
        public List<RiskControlDto> Controls { get; set; }
        public List<RiskMitigationDto> Mitigations { get; set; }

        public int EffectiveControlsCount { get; set; }
        public decimal ControlEffectivenessPercent { get; set; }
        public decimal MitigationProgressPercent { get; set; }
        public decimal RiskReductionPercent { get; set; }

        // ==================== Task Data ====================
        /// <summary>
        /// Tasks linked to this risk hazard
        /// </summary>
        public List<TodolistDto> Tasks { get; set; }

        // ==================== Chart Data ====================
        /// <summary>
        /// Risk progression data (Base, Current, Residual)
        /// </summary>
        public RiskProgressionData RiskProgression { get; set; }

        /// <summary>
        /// Controls breakdown by status
        /// </summary>
        public ControlsBreakdownData ControlsBreakdown { get; set; }

        /// <summary>
        /// Tasks completion breakdown
        /// </summary>
        public TasksBreakdownData TasksBreakdown { get; set; }
    }

    /// <summary>
    /// Risk progression data for line chart
    /// Shows Base → Current → Residual improvement
    /// </summary>
    public class RiskProgressionData
    {
        public List<string> Categories { get; set; } // ["Base Risk", "Current Risk", "Residual Risk"]
        public List<int> ScoreValues { get; set; } // [20, 16, 12] - Calculated integer scores
        public List<int> LikelihoodValues { get; set; } // [5, 4, 3] - Optional: For reference
        public List<int> ConsequenceValues { get; set; } // [4, 4, 4] - Optional: For reference
    }

    /// <summary>
    /// Controls breakdown for pie/donut chart
    /// </summary>
    public class ControlsBreakdownData
    {
        public int Ineffective { get; set; } // 0-32%
        public int Weak { get; set; } // 33-66%
        public int Satisfactory { get; set; } // 67-99%
        public int Strong { get; set; } // 100%
    }

    /// <summary>
    /// Tasks breakdown for donut chart
    /// </summary>
    public class TasksBreakdownData
    {
        public int Completed { get; set; }
        public int InProgress { get; set; }
        public int Pending { get; set; }
        public int Overdue { get; set; }
    }
}
