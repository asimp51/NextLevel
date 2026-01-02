using System;

namespace GRC.RiskManagement.Dtos
{
    /// <summary>
    /// DTO for Enterprise Risk Exposure Dashboard
    /// Represents aggregated risk exposure data for a Risk Category (RiskType)
    /// </summary>
    public class CategoryExposureDto
    {
        // Identity
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }

        // Exposure Score (Column 2 in dashboard)
        public decimal ExposureScore { get; set; }
        public string Color { get; set; }

        // Trend (Column 3 in dashboard)
        public string Trend { get; set; }
        public string TrendDisplay
        {
            get
            {
                if (Trend == "Up")
                    return "↑ Up";
                else if (Trend == "Down")
                    return "↓ Down";
                else
                    return "→ Stable";
            }
        }

        // Mitigation Progress (Column 4 in dashboard)
        public decimal MitigationProgress { get; set; }
        public string ProgressBarVisual { get; set; }
        public string ProgressText => $"{MitigationProgress:F0}%";

        // Open Tasks (Column 5 in dashboard)
        public int OpenTasks { get; set; }
        public string OpenTasksDisplay => OpenTasks > 0 ? $"{OpenTasks}️⃣" : "0️⃣";

        // Status (Column 6 in dashboard)
        public string Status { get; set; }
        public string StatusIcon { get; set; }

        // Additional Statistics
        public int TotalRisks { get; set; }
        public int EscalatedRisks { get; set; }
        public int TotalTasks { get; set; }
        public int CompletedTasks { get; set; }

        // For dashboard navigation
        public string DashboardUrl => $"/App/Risks?riskTypeId={CategoryId}";

        // Trend calculation helpers
        public decimal? PreviousMonthScore { get; set; }
        public decimal? ScoreChange => PreviousMonthScore.HasValue
     ? (decimal?)(ExposureScore - PreviousMonthScore.Value)
     : null;
    }
}
