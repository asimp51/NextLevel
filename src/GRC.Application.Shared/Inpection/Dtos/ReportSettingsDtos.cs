using System;

namespace GRC.Inpection.Dtos
{
    /// <summary>
    /// Input for saving report settings
    /// </summary>
    public class SaveReportSettingsInput
    {
        public int InspectionId { get; set; }

        /// <summary>
        /// JSON string containing report section toggles
        /// </summary>
        public string ReportSettings { get; set; }
    }

    /// <summary>
    /// Output containing report settings
    /// </summary>
    public class ReportSettingsDto
    {
        public int InspectionId { get; set; }

        /// <summary>
        /// JSON string containing report section toggles
        /// </summary>
        public string ReportSettings { get; set; }

        /// <summary>
        /// Indicates if settings are from checklist defaults (true) or inspection-specific (false)
        /// </summary>
        public bool IsDefault { get; set; }

        // Parsed section flags for easy access
        public bool Header { get; set; } = true;
        public bool Details { get; set; } = true;
        public bool Summary { get; set; } = true;
        public bool Questions { get; set; } = true;
        public bool Notes { get; set; } = true;
        public bool Media { get; set; } = true;
        public bool Actions { get; set; } = true;
        public bool Signatures { get; set; } = true;
        public bool Footer { get; set; } = true;
    }
}
