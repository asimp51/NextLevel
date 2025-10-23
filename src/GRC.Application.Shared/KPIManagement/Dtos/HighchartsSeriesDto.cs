using System;
using System.Collections.Generic;

namespace GRC.KPIManagement.Dtos
{
    /// <summary>
    /// Highcharts series data DTO - compatible with Highcharts series format
    /// </summary>
    public class HighchartsSeriesDto
    {
        /// <summary>
        /// Series name (e.g., "Actual", "Target", "Average")
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Data points - can be numbers, arrays [x, y], or objects {x, y, custom}
        /// For time-series: Use UTC timestamps for X values
        /// </summary>
        public List<object> Data { get; set; }

        /// <summary>
        /// Chart type for this series (line, column, spline, area, etc.)
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// Series color (hex code or Highcharts color name)
        /// </summary>
        public string Color { get; set; }

        /// <summary>
        /// Y-axis index (0 = primary, 1 = secondary)
        /// </summary>
        public int? YAxis { get; set; }

        /// <summary>
        /// Tooltip value suffix (e.g., "%", "$", "visitors")
        /// </summary>
        public string TooltipSuffix { get; set; }

        /// <summary>
        /// Enable/disable marker dots on line
        /// </summary>
        public bool? ShowMarker { get; set; }

        /// <summary>
        /// Dash style (Solid, ShortDash, ShortDot, Dash, Dot, etc.)
        /// Used for target/average lines
        /// </summary>
        public string DashStyle { get; set; }

        /// <summary>
        /// Line width in pixels
        /// </summary>
        public int? LineWidth { get; set; }

        /// <summary>
        /// Z-index for stacking order
        /// </summary>
        public int? ZIndex { get; set; }

        /// <summary>
        /// Drill-down series ID (for interactive drill-down)
        /// </summary>
        public string DrilldownId { get; set; }

        public HighchartsSeriesDto()
        {
            Data = new List<object>();
            Type = "line"; // Default to line chart
            LineWidth = 2;
        }
    }
}
