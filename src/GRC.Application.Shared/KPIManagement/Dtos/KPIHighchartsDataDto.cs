using System;
using System.Collections.Generic;

namespace GRC.KPIManagement.Dtos
{
    /// <summary>
    /// Main DTO for Highcharts chart data - follows SimpleKPI.com pattern
    /// </summary>
    public class KPIHighchartsDataDto
    {
        /// <summary>
        /// KPI ID
        /// </summary>
        public int KPIId { get; set; }

        /// <summary>
        /// KPI name for chart title
        /// </summary>
        public string KPIName { get; set; }

        /// <summary>
        /// KPI description for subtitle
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Metric/unit (%, $, visitors, etc.)
        /// </summary>
        public string Metric { get; set; }

        /// <summary>
        /// Chart type (line, column, area, pie, gauge, combination)
        /// </summary>
        public string ChartType { get; set; }

        /// <summary>
        /// Categories for X-axis (for category-based charts)
        /// For time-series, use null and rely on Data timestamps
        /// </summary>
        public List<string> Categories { get; set; }

        /// <summary>
        /// Series data (Actual, Target, Average, etc.)
        /// </summary>
        public List<HighchartsSeriesDto> Series { get; set; }

        /// <summary>
        /// Target value for plot line
        /// </summary>
        public decimal? TargetValue { get; set; }

        /// <summary>
        /// Average value for plot line
        /// </summary>
        public decimal? AverageValue { get; set; }

        /// <summary>
        /// Y-axis minimum value
        /// </summary>
        public decimal? YAxisMin { get; set; }

        /// <summary>
        /// Y-axis maximum value
        /// </summary>
        public decimal? YAxisMax { get; set; }

        /// <summary>
        /// Enable drill-down functionality
        /// </summary>
        public bool EnableDrilldown { get; set; }

        /// <summary>
        /// Drill-down series data (for interactive drill-down)
        /// </summary>
        public List<HighchartsDrilldownSeriesDto> DrilldownSeries { get; set; }

        /// <summary>
        /// Current drill-down level (Year, Quarter, Month, Week, Day)
        /// </summary>
        public string CurrentLevel { get; set; }

        /// <summary>
        /// Parent drill-down context (for breadcrumb navigation)
        /// </summary>
        public string ParentLevel { get; set; }

        /// <summary>
        /// Date range for the data
        /// </summary>
        public DateTime? StartDate { get; set; }

        /// <summary>
        /// Date range end
        /// </summary>
        public DateTime? EndDate { get; set; }

        /// <summary>
        /// Frequency (Daily, Weekly, Monthly, Quarterly, Yearly)
        /// </summary>
        public string Frequency { get; set; }

        /// <summary>
        /// Show target line
        /// </summary>
        public bool ShowTarget { get; set; }

        /// <summary>
        /// Show average line
        /// </summary>
        public bool ShowAverage { get; set; }

        /// <summary>
        /// Show data labels on points
        /// </summary>
        public bool ShowDataLabels { get; set; }

        /// <summary>
        /// Enable export functionality
        /// </summary>
        public bool EnableExport { get; set; }

        /// <summary>
        /// Custom color palette (array of hex colors)
        /// </summary>
        public List<string> ColorPalette { get; set; }

        /// <summary>
        /// RAG threshold 1 - Red boundary (e.g., 75%)
        /// </summary>
        public decimal? RAG01 { get; set; }

        /// <summary>
        /// RAG threshold 2 - Red→Amber boundary (e.g., 90%)
        /// </summary>
        public decimal? RAG02 { get; set; }

        /// <summary>
        /// RAG threshold 3 - Amber→Green boundary (e.g., 100%)
        /// </summary>
        public decimal? RAG03 { get; set; }

        /// <summary>
        /// RAG threshold 4 - Green upper limit (e.g., 110%)
        /// </summary>
        public decimal? RAG04 { get; set; }

        public KPIHighchartsDataDto()
        {
            Series = new List<HighchartsSeriesDto>();
            DrilldownSeries = new List<HighchartsDrilldownSeriesDto>();
            Categories = new List<string>();
            ColorPalette = new List<string>();
            ChartType = "line";
            CurrentLevel = "Month";
            EnableDrilldown = true;
            ShowTarget = true;
            ShowAverage = false;
            ShowDataLabels = false;
            EnableExport = true;
        }
    }

    /// <summary>
    /// Drill-down series for interactive navigation
    /// </summary>
    public class HighchartsDrilldownSeriesDto
    {
        /// <summary>
        /// Series ID matching the DrilldownId in parent series
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Series name
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Data points for this drill-down level
        /// </summary>
        public List<object> Data { get; set; }

        /// <summary>
        /// Drill-down level (Quarter, Month, Week, Day)
        /// </summary>
        public string Level { get; set; }

        public HighchartsDrilldownSeriesDto()
        {
            Data = new List<object>();
        }
    }
}
