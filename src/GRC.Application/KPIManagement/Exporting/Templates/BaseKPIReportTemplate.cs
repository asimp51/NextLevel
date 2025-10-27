using GRC.KPIManagement.Dtos;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GRC.KPIManagement.Exporting.Templates
{
    /// <summary>
    /// Base class for KPI report templates with shared utilities
    /// </summary>
    public abstract class BaseKPIReportTemplate : IKPIReportTemplate
    {
        public abstract string TemplateName { get; }
        public abstract string Description { get; }

        public abstract Task<string> GenerateHtml(ExportKPIReportToPdfInput input, KPIHighchartsDataDto[] kpiData);

        /// <summary>
        /// Get common CSS styles for all templates
        /// </summary>
        protected string GetCommonStyles()
        {
            return @"
                * { margin: 0; padding: 0; box-sizing: border-box; }
                body { font-family: 'Segoe UI', Arial, sans-serif; font-size: 12px; color: #333; line-height: 1.6; }
                .container { padding: 20px; }
                h1 { color: #4572A7; font-size: 24px; margin-bottom: 20px; border-bottom: 3px solid #4572A7; padding-bottom: 10px; }
                h2 { color: #666; font-size: 18px; margin-top: 30px; margin-bottom: 15px; border-bottom: 2px solid #eee; padding-bottom: 8px; }
                h3 { color: #555; font-size: 14px; margin-top: 20px; margin-bottom: 10px; }

                .info-box { background: #f8f9fa; border-left: 4px solid #4572A7; padding: 15px; margin-bottom: 20px; }
                .info-row { margin: 5px 0; }
                .info-label { font-weight: 600; color: #555; display: inline-block; width: 150px; }
                .info-value { color: #333; }

                .summary-cards { display: grid; grid-template-columns: repeat(3, 1fr); gap: 15px; margin: 20px 0; }
                .card { background: white; border: 1px solid #e0e0e0; border-radius: 6px; padding: 15px; box-shadow: 0 2px 4px rgba(0,0,0,0.05); }
                .card-title { font-size: 11px; color: #666; text-transform: uppercase; margin-bottom: 8px; }
                .card-value { font-size: 20px; font-weight: 600; color: #4572A7; margin-bottom: 5px; }
                .card-subtitle { font-size: 10px; color: #999; }

                .badge { display: inline-block; padding: 3px 8px; border-radius: 3px; font-size: 10px; font-weight: 600; }
                .badge-success { background: #22C55E; color: white; }
                .badge-warning { background: #F59E0B; color: white; }
                .badge-danger { background: #EF4444; color: white; }
                .badge-info { background: #3B82F6; color: white; }

                table { width: 100%; border-collapse: collapse; margin: 15px 0; font-size: 11px; }
                th { background: #4572A7; color: white; padding: 10px; text-align: left; font-weight: 600; }
                td { padding: 8px 10px; border-bottom: 1px solid #eee; }
                tr:nth-child(even) td { background: #f8f9fa; }

                .page-break { page-break-after: always; }
                .text-center { text-align: center; }
                .text-right { text-align: right; }
                .mt-20 { margin-top: 20px; }
                .mb-10 { margin-bottom: 10px; }
            ";
        }

        /// <summary>
        /// Format value with metric
        /// </summary>
        protected string FormatValue(decimal value, string metric)
        {
            if (string.IsNullOrEmpty(metric))
                return value.ToString("N2");

            var metricLower = metric.ToLower();
            switch (metricLower)
            {
                case "%":
                    return $"{value:N2}%";
                case "$":
                case "usd":
                case "dollars":
                    return $"${value:N2}";
                case "€":
                case "eur":
                case "euros":
                    return $"€{value:N2}";
                case "£":
                case "gbp":
                case "pounds":
                    return $"£{value:N2}";
                case "¥":
                case "yen":
                    return $"¥{value:N0}";
                default:
                    return $"{value:N2} {metric}";
            }
        }

        /// <summary>
        /// Get report type display name
        /// </summary>
        protected string GetReportTypeName(string reportType)
        {
            if (string.IsNullOrEmpty(reportType))
                return "KPI Report";

            switch (reportType.ToLower())
            {
                case "summary":
                    return "KPI Summary Report";
                case "trend":
                    return "KPI Trend Analysis Report";
                case "comparison":
                    return "KPI Comparison Report";
                case "performance":
                    return "KPI Performance Report";
                case "detailed":
                    return "Detailed KPI Data Report";
                default:
                    return "KPI Report";
            }
        }

        /// <summary>
        /// Generate RAG status badge
        /// </summary>
        protected string GetRAGBadge(decimal achievement)
        {
            var statusClass = achievement >= 100 ? "badge-success" : (achievement >= 80 ? "badge-warning" : "badge-danger");
            var statusText = achievement >= 100 ? "Achieved" : (achievement >= 80 ? "Near Target" : "Below Target");
            return $"<span class='badge {statusClass}'>{statusText}</span>";
        }

        /// <summary>
        /// Generate hyperlink for KPI if base URL is provided
        /// </summary>
        protected string GetKPINameLink(string kpiName, int kpiId, string baseUrl)
        {
            if (!string.IsNullOrEmpty(baseUrl))
            {
                return $"<a href='{baseUrl}/App/KPIs/Dashboard?kpiId={kpiId}' style='color:#4572A7; text-decoration:none;'>{kpiName}</a>";
            }
            return kpiName;
        }

        /// <summary>
        /// Generate chart HTML (embedded image or placeholder)
        /// </summary>
        protected string GetChartHtml(KPIHighchartsDataDto kpi, ExportKPIReportToPdfInput input)
        {
            if (input.ChartImages != null && input.ChartImages.ContainsKey(kpi.KPIId))
            {
                var chartImage = input.ChartImages[kpi.KPIId];
                if (!string.IsNullOrEmpty(chartImage))
                {
                    return $@"
                        <div style='text-align:center; margin:20px 0;'>
                            <img src='data:image/png;base64,{chartImage}' style='max-width:100%; height:auto; border:1px solid #e0e0e0;' />
                        </div>";
                }
            }
            return $"<p style='color:#888; font-style:italic; text-align:center; padding:40px; background:#f5f5f5; border:1px dashed #ccc;'>[Chart for {kpi.KPIName}]</p>";
        }
    }
}
