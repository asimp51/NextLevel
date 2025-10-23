using System;
using Abp.Application.Services.Dto;

namespace GRC.KPIManagement.Dtos
{
    /// <summary>
    /// Input DTO for GetKPIChartDataV2 - Highcharts version
    /// </summary>
    public class GetKPIChartDataV2Input
    {
        /// <summary>
        /// KPI ID
        /// </summary>
        public int KPIId { get; set; }

        /// <summary>
        /// Chart type (line, column, area, pie, gauge, combination)
        /// </summary>
        public string ChartType { get; set; }

        /// <summary>
        /// Start date for data range
        /// </summary>
        public DateTime? StartDate { get; set; }

        /// <summary>
        /// End date for data range
        /// </summary>
        public DateTime? EndDate { get; set; }

        /// <summary>
        /// Frequency for data aggregation (Daily, Weekly, Monthly, Quarterly, Yearly)
        /// </summary>
        public string Frequency { get; set; }

        /// <summary>
        /// Drill-down level (Year, Quarter, Month, Week, Day)
        /// </summary>
        public string DrilldownLevel { get; set; }

        /// <summary>
        /// Parent drill-down date context (for drilling into specific year/quarter/month)
        /// </summary>
        public DateTime? DrilldownContext { get; set; }

        /// <summary>
        /// Compare with second KPI (for comparison charts)
        /// </summary>
        public int? CompareKPIId { get; set; }

        /// <summary>
        /// Filter by specific users (comma-separated user IDs)
        /// </summary>
        public string UserIds { get; set; }

        /// <summary>
        /// Filter by departments (comma-separated department IDs)
        /// </summary>
        public string DepartmentIds { get; set; }

        /// <summary>
        /// Show target line
        /// </summary>
        public bool ShowTarget { get; set; }

        /// <summary>
        /// Show average line
        /// </summary>
        public bool ShowAverage { get; set; }

        /// <summary>
        /// Show cumulative data
        /// </summary>
        public bool ShowCumulative { get; set; }

        /// <summary>
        /// Show data labels on chart
        /// </summary>
        public bool ShowDataLabels { get; set; }

        public GetKPIChartDataV2Input()
        {
            ChartType = "line";
            Frequency = "Monthly";
            DrilldownLevel = "Month";
            ShowTarget = true;
            ShowAverage = false;
            ShowCumulative = false;
            ShowDataLabels = false;
        }
    }
}
