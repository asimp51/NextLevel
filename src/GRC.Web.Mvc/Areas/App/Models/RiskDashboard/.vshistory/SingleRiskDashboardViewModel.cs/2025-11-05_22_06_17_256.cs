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
        public CreateOrEditRiskHazardDto RiskHazard { get; set; }
        public string RiskTypeName { get; set; }
        public string RiskActivityName { get; set; }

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

        // ==================== Matrix Configuration ====================
        public RiskMatrixConfig BaseRiskMatrix { get; set; }
        public RiskMatrixConfig CurrentRiskMatrix { get; set; }
        public RiskMatrixConfig ResidualRiskMatrix { get; set; }

        // ==================== Risk Positions (for Heat Map) ====================
        public RiskPositionData BaseRiskPosition { get; set; }
        public RiskPositionData CurrentRiskPosition { get; set; }
        public RiskPositionData ResidualRiskPosition { get; set; }

        /// <summary>
        /// ALL base risk positions from ALL hazards (for comprehensive heat map)
        /// </summary>
        public List<RiskPositionData> AllBaseRiskPositions { get; set; }

        /// <summary>
        /// ALL current risk positions from ALL hazards (for comprehensive heat map)
        /// </summary>
        public List<RiskPositionData> AllCurrentRiskPositions { get; set; }

        /// <summary>
        /// ALL residual risk positions from ALL hazards (for comprehensive heat map)
        /// </summary>
        public List<RiskPositionData> AllResidualRiskPositions { get; set; }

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
        public List<GetTodolistForViewDto> Tasks { get; set; }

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
    /// Parsed risk matrix configuration from JSON
    /// </summary>
    public class RiskMatrixConfig
    {
        public int MatrixId { get; set; }
        public string MatrixName { get; set; }
        public List<LikelihoodDto> LikelihoodList { get; set; }
        public List<ConsequenceDto> ConsequencesList { get; set; }
        public List<LegendKeyDto> LegendKeyList { get; set; }

        /// <summary>
        /// Matrix dimensions
        /// </summary>
        public int Rows => LikelihoodList?.Count ?? 5;
        public int Columns => ConsequencesList?.Count ?? 5;
    }

    /// <summary>
    /// Risk position on matrix for heat map markers
    /// </summary>
    public class RiskPositionData
    {
        public string Type { get; set; } // "Base", "Current", "Residual"
        public int LikelihoodValue { get; set; }
        public int ConsequenceValue { get; set; }
        public int Score { get; set; }
        public string RatingName { get; set; }
        public string RatingColor { get; set; }
        public string HazardName { get; set; } // Hazard name for tooltip on heat map
    }

    /// <summary>
    /// Risk progression data for line chart
    /// Shows Base → Current → Residual improvement
    /// </summary>
    public class RiskProgressionData
    {
        public List<string> Categories { get; set; } // ["Base Risk", "Current Risk", "Residual Risk"]
        public List<int> ScoreValues { get; set; } // [20, 16, 12]
        public List<int> LikelihoodValues { get; set; } // [5, 4, 3]
        public List<int> ConsequenceValues { get; set; } // [4, 4, 4]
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
