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
    }
}
