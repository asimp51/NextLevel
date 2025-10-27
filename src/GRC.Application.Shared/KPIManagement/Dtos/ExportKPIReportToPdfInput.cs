using System;
using System.Collections.Generic;

namespace GRC.KPIManagement.Dtos
{
    public class ExportKPIReportToPdfInput
    {
        /// <summary>
        /// List of KPI IDs to include in the report
        /// </summary>
        public List<int> KPIIds { get; set; }

        /// <summary>
        /// Start date for the report data
        /// </summary>
        public DateTime StartDate { get; set; }

        /// <summary>
        /// End date for the report data
        /// </summary>
        public DateTime EndDate { get; set; }

        /// <summary>
        /// Report type: summary, trend, comparison, performance, detailed
        /// </summary>
        public string ReportType { get; set; }

        /// <summary>
        /// Frequency filter: Daily, Weekly, Monthly, Quarterly, Yearly
        /// </summary>
        public string Frequency { get; set; }

        /// <summary>
        /// Department/Organization Unit ID filter
        /// </summary>
        public long? DepartmentId { get; set; }

        /// <summary>
        /// Category ID filter
        /// </summary>
        public int? CategoryId { get; set; }

        /// <summary>
        /// Include charts in the PDF
        /// </summary>
        public bool IncludeCharts { get; set; }

        /// <summary>
        /// Include data tables in the PDF
        /// </summary>
        public bool IncludeTables { get; set; }

        /// <summary>
        /// Include target values
        /// </summary>
        public bool IncludeTargets { get; set; }

        /// <summary>
        /// Include RAG (Red-Amber-Green) status
        /// </summary>
        public bool IncludeRAG { get; set; }

        /// <summary>
        /// Report title (optional, defaults to "KPI Report")
        /// </summary>
        public string ReportTitle { get; set; }

        /// <summary>
        /// Watermark text (e.g., "DRAFT", "CONFIDENTIAL")
        /// </summary>
        public string Watermark { get; set; }

        /// <summary>
        /// Watermark opacity (0-100, default 30)
        /// </summary>
        public int WatermarkAlpha { get; set; } = 30;

        /// <summary>
        /// Company logo URL for header
        /// </summary>
        public string CompanyLogoUrl { get; set; }

        /// <summary>
        /// Base URL for interactive drill-down links
        /// </summary>
        public string BaseUrl { get; set; }

        /// <summary>
        /// Chart images as base64 strings (key: KPIId, value: base64 image data)
        /// </summary>
        public Dictionary<int, string> ChartImages { get; set; }

        /// <summary>
        /// Report template type: standard, executive, detailed, comparison
        /// </summary>
        public string TemplateType { get; set; } = "standard";

        /// <summary>
        /// KPI data array (chart data for the report)
        /// </summary>
        public KPIHighchartsDataDto[] KPIData { get; set; }
    }
}
