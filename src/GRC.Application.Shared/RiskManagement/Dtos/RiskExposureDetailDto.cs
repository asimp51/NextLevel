using System;

namespace GRC.RiskManagement.Dtos
{
    /// <summary>
    /// DTO for Risk Exposure Detail Modal
    /// Shows individual Risks filtered by RiskType with calculated exposure metrics
    /// </summary>
    public class RiskExposureDetailDto
    {
        // Risk Identity
        public int RiskId { get; set; }
        public string RiskTitle { get; set; }
        public string RiskDescription { get; set; }

        // Exposure Metrics (Calculated from filtered RiskHazards only)
        public decimal ExposureScore { get; set; }
        public string ExposureColor { get; set; }

        // Mitigation Progress
        public decimal MitigationProgress { get; set; }
        public string ProgressBarVisual { get; set; }
        public string ProgressText => $"{MitigationProgress:F0}%";

        // Task Tracking
        public int OpenTasks { get; set; }
        public int CompletedTasks { get; set; }
        public int TotalTasks { get; set; }

        // Status
        public string Status { get; set; }
        public string StatusIcon { get; set; }

        // Additional Info
        public int TotalHazardsInCategory { get; set; } // Count of RiskHazards in this RiskType for this Risk
        public DateTime? DueDate { get; set; }
        public string RiskOwnerName { get; set; }
    }
}
