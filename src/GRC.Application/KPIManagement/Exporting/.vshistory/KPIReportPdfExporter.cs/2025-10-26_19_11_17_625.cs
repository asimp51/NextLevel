using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.Dto;
using GRC.KPIManagement.Dtos;
using GRC.Storage;
using SelectPdf;

namespace GRC.KPIManagement.Exporting
{
    public class KPIReportPdfExporter : GRCAppServiceBase, IKPIReportPdfExporter
    {
        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;
        private readonly ITempFileCacheManager _tempFileCacheManager;

        public KPIReportPdfExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
            ITempFileCacheManager tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
            _tempFileCacheManager = tempFileCacheManager;
        }

        public async Task<FileDto> ExportToPdf(ExportKPIReportToPdfInput input, KPIHighchartsDataDto[] kpiData)
        {
            var htmlContent = await GenerateHtmlContent(input, kpiData);

            // Configure PDF converter
            var converter = new HtmlToPdf();

            // PDF options
            converter.Options.PdfPageSize = PdfPageSize.A4;
            converter.Options.PdfPageOrientation = PdfPageOrientation.Portrait;
            converter.Options.WebPageWidth = 1024;
            converter.Options.WebPageHeight = 0; // Auto
            converter.Options.MarginTop = 20;
            converter.Options.MarginBottom = 20;
            converter.Options.MarginLeft = 15;
            converter.Options.MarginRight = 15;

            // Watermark configuration (if text is provided)
            if (!string.IsNullOrEmpty(input.Watermark))
            {
                // Watermark properties are set directly on HtmlToPdf, not Options
                // They will be applied automatically during conversion
                // Note: SelectPdf.NetCore 24.1.0 has limited watermark API
                // For advanced watermark features, consider adding text overlay in HTML
            }

            // Note: Hyperlinks are enabled by default in SelectPdf

            // Header
            converter.Options.DisplayHeader = true;
            converter.Header.DisplayOnFirstPage = true;
            converter.Header.DisplayOnOddPages = true;
            converter.Header.DisplayOnEvenPages = true;
            converter.Header.Height = 50;

            var logoHtml = !string.IsNullOrEmpty(input.CompanyLogoUrl)
                ? $"<img src='{input.CompanyLogoUrl}' style='height:35px; margin-bottom:5px;' /><br>"
                : "";

            var headerHtml = $@"
                <div style='text-align:center; padding:10px; border-bottom:2px solid #4572A7;'>
                    {logoHtml}
                    <h3 style='margin:0; color:#4572A7;'>{input.ReportTitle ?? "KPI Report"}</h3>
                    <p style='margin:5px 0; font-size:10px; color:#666;'>
                        {input.StartDate:MMM dd, yyyy} - {input.EndDate:MMM dd, yyyy}
                    </p>
                </div>";

            // Create PdfHtmlSection for header
            var headerSection = new PdfHtmlSection(headerHtml, string.Empty);
            converter.Header.Add(headerSection);

            // Footer
            converter.Options.DisplayFooter = true;
            converter.Footer.DisplayOnFirstPage = true;
            converter.Footer.DisplayOnOddPages = true;
            converter.Footer.DisplayOnEvenPages = true;
            converter.Footer.Height = 40;

            var footerHtml = @"
                <div style='text-align:center; padding:10px; border-top:1px solid #ddd; font-size:10px; color:#666;'>
                    Generated on {date} | Page {page} of {total}
                </div>";

            // Create PdfHtmlSection for footer
            var footerSection = new PdfHtmlSection(footerHtml, string.Empty);
            converter.Footer.Add(footerSection);

            // Convert HTML to PDF
            var pdfDocument = converter.ConvertHtmlString(htmlContent);

            // Save to byte array
            byte[] pdfBytes = pdfDocument.Save();
            pdfDocument.Close();

            // Cache the file
            var fileName = $"KPI_Report_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
            var file = new FileDto(fileName, "application/pdf");

            _tempFileCacheManager.SetFile(file.FileToken, pdfBytes);

            return await Task.FromResult(file);
        }

        private async Task<string> GenerateHtmlContent(ExportKPIReportToPdfInput input, KPIHighchartsDataDto[] kpiData)
        {
            var html = new StringBuilder();

            // Add watermark CSS if watermark text is provided
            var watermarkStyle = "";
            if (!string.IsNullOrEmpty(input.Watermark))
            {
                var opacity = input.WatermarkAlpha / 100.0;
                watermarkStyle = $@"
        .watermark {{
            position: fixed;
            top: 50%;
            left: 50%;
            transform: translate(-50%, -50%) rotate(-45deg);
            font-size: 72px;
            font-weight: bold;
            color: #999;
            opacity: {opacity:F2};
            z-index: -1;
            white-space: nowrap;
            pointer-events: none;
        }}";
            }

            html.Append($@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <style>
        * {{ margin: 0; padding: 0; box-sizing: border-box; }}
        body {{ font-family: 'Segoe UI', Arial, sans-serif; font-size: 12px; color: #333; line-height: 1.6; position: relative; }}
        .container {{ padding: 20px; position: relative; }}
        h1 {{ color: #4572A7; font-size: 24px; margin-bottom: 20px; border-bottom: 3px solid #4572A7; padding-bottom: 10px; }}
        h2 {{ color: #666; font-size: 18px; margin-top: 30px; margin-bottom: 15px; border-bottom: 2px solid #eee; padding-bottom: 8px; }}
        h3 {{ color: #555; font-size: 14px; margin-top: 20px; margin-bottom: 10px; }}

        .info-box {{ background: #f8f9fa; border-left: 4px solid #4572A7; padding: 15px; margin-bottom: 20px; }}
        .info-row {{ margin: 5px 0; }}
        .info-label {{ font-weight: 600; color: #555; display: inline-block; width: 150px; }}
        .info-value {{ color: #333; }}

        .summary-cards {{ display: grid; grid-template-columns: repeat(3, 1fr); gap: 15px; margin: 20px 0; }}
        .card {{ background: white; border: 1px solid #e0e0e0; border-radius: 6px; padding: 15px; box-shadow: 0 2px 4px rgba(0,0,0,0.05); }}
        .card-title {{ font-size: 11px; color: #666; text-transform: uppercase; margin-bottom: 8px; }}
        .card-value {{ font-size: 20px; font-weight: 600; color: #4572A7; margin-bottom: 5px; }}
        .card-subtitle {{ font-size: 10px; color: #999; }}

        .badge {{ display: inline-block; padding: 3px 8px; border-radius: 3px; font-size: 10px; font-weight: 600; }}
        .badge-success {{ background: #22C55E; color: white; }}
        .badge-warning {{ background: #F59E0B; color: white; }}
        .badge-danger {{ background: #EF4444; color: white; }}
        .badge-info {{ background: #3B82F6; color: white; }}

        table {{ width: 100%; border-collapse: collapse; margin: 15px 0; font-size: 11px; }}
        th {{ background: #4572A7; color: white; padding: 10px; text-align: left; font-weight: 600; }}
        td {{ padding: 8px 10px; border-bottom: 1px solid #eee; }}
        tr:nth-child(even) td {{ background: #f8f9fa; }}

        .metric {{ font-size: 9px; color: #888; font-style: italic; }}
        .page-break {{ page-break-after: always; }}
        .text-center {{ text-align: center; }}
        .text-right {{ text-align: right; }}
        .mt-20 {{ margin-top: 20px; }}
        .mb-10 {{ margin-bottom: 10px; }}
        {watermarkStyle}
    </style>
</head>
<body>
    {(!string.IsNullOrEmpty(input.Watermark) ? $"<div class='watermark'>{input.Watermark}</div>" : "")}
    <div class='container'>
");

            // Report Information
            html.Append("<div class='info-box'>");
            html.Append($"<div class='info-row'><span class='info-label'>Report Type:</span><span class='info-value'>{GetReportTypeName(input.ReportType)}</span></div>");
            html.Append($"<div class='info-row'><span class='info-label'>Date Range:</span><span class='info-value'>{input.StartDate:MMM dd, yyyy} - {input.EndDate:MMM dd, yyyy}</span></div>");
            html.Append($"<div class='info-row'><span class='info-label'>KPIs Included:</span><span class='info-value'>{kpiData.Length} KPI(s)</span></div>");
            if (!string.IsNullOrEmpty(input.Frequency))
                html.Append($"<div class='info-row'><span class='info-label'>Frequency:</span><span class='info-value'>{input.Frequency}</span></div>");
            html.Append($"<div class='info-row'><span class='info-label'>Generated:</span><span class='info-value'>{DateTime.Now:MMM dd, yyyy HH:mm}</span></div>");
            html.Append("</div>");

            // KPI Summary Cards
            if (input.ReportType == "summary" || input.ReportType == "performance")
            {
                html.Append("<h2>KPI Summary</h2>");
                html.Append("<div class='summary-cards'>");

                foreach (var kpi in kpiData)
                {
                    var latestDataPoint = kpi.Series?.FirstOrDefault()?.Data?.LastOrDefault();
                    var latestValue = latestDataPoint != null && latestDataPoint is object[] arr && arr.Length > 1
                        ? Convert.ToDecimal(arr[1])
                        : 0;
                    var targetValue = kpi.TargetValue ?? 0;
                    var achievement = targetValue > 0 ? (latestValue / targetValue * 100) : 0;
                    var statusBadge = achievement >= 100 ? "badge-success" : (achievement >= 80 ? "badge-warning" : "badge-danger");
                    var statusText = achievement >= 100 ? "On Target" : (achievement >= 80 ? "Near Target" : "Below Target");

                    // Create hyperlink for KPI name if base URL provided
                    var kpiNameDisplay = !string.IsNullOrEmpty(input.BaseUrl)
                        ? $"<a href='{input.BaseUrl}/App/KPIs/Dashboard?kpiId={kpi.KPIId}' style='color:#4572A7; text-decoration:none;'>{kpi.KPIName}</a>"
                        : kpi.KPIName;

                    html.Append($@"
                        <div class='card'>
                            <div class='card-title'>{kpiNameDisplay}</div>
                            <div class='card-value'>{FormatValue(latestValue, kpi.Metric)}</div>
                            <div class='card-subtitle'>
                                Target: {FormatValue(targetValue, kpi.Metric)} |
                                <span class='badge {statusBadge}'>{statusText}</span>
                            </div>
                        </div>
                    ");
                }

                html.Append("</div>");
            }

            // Individual KPI Details
            foreach (var kpi in kpiData)
            {
                html.Append($"<div class='page-break'></div>");

                // Add hyperlink to KPI name in detail section
                var kpiDetailTitle = !string.IsNullOrEmpty(input.BaseUrl)
                    ? $"<a href='{input.BaseUrl}/App/KPIs/Dashboard?kpiId={kpi.KPIId}' style='color:#666; text-decoration:none;'>{kpi.KPIName}</a>"
                    : kpi.KPIName;

                html.Append($"<h2>{kpiDetailTitle}</h2>");

                if (!string.IsNullOrEmpty(kpi.Description))
                {
                    html.Append($"<p style='color:#666; margin-bottom:15px;'>{kpi.Description}</p>");
                }

                // KPI Data Table
                if (input.IncludeTables && kpi.Series?.Any() == true)
                {
                    html.Append("<h3>Data Table</h3>");
                    html.Append("<table>");
                    html.Append("<thead><tr>");
                    html.Append("<th>Period</th>");
                    html.Append("<th>Actual Value</th>");
                    if (input.IncludeTargets)
                        html.Append("<th>Target</th>");
                    if (input.IncludeRAG)
                        html.Append("<th>Achievement</th><th>Status</th>");
                    html.Append("</tr></thead>");
                    html.Append("<tbody>");

                    var categories = kpi.Categories ?? new List<string>();
                    var seriesData = kpi.Series.FirstOrDefault()?.Data ?? new List<object>();

                    for (int i = 0; i < Math.Min(categories.Count, seriesData.Count); i++)
                    {
                        var dataPoint = seriesData[i];
                        var actual = dataPoint is object[] arr && arr.Length > 1
                            ? Convert.ToDecimal(arr[1])
                            : 0;
                        var target = kpi.TargetValue ?? 0;
                        var achievement = target > 0 ? (actual / target * 100) : 0;
                        var statusClass = achievement >= 100 ? "badge-success" : (achievement >= 80 ? "badge-warning" : "badge-danger");
                        var statusText = achievement >= 100 ? "Achieved" : (achievement >= 80 ? "Near Target" : "Below Target");

                        html.Append("<tr>");
                        html.Append($"<td>{categories[i]}</td>");
                        html.Append($"<td>{FormatValue(actual, kpi.Metric)}</td>");
                        if (input.IncludeTargets)
                            html.Append($"<td>{FormatValue(target, kpi.Metric)}</td>");
                        if (input.IncludeRAG)
                        {
                            html.Append($"<td>{achievement:F1}%</td>");
                            html.Append($"<td><span class='badge {statusClass}'>{statusText}</span></td>");
                        }
                        html.Append("</tr>");
                    }

                    html.Append("</tbody>");
                    html.Append("</table>");
                }

                // Chart Image or Placeholder
                if (input.IncludeCharts)
                {
                    html.Append("<h3>Trend Chart</h3>");

                    // Check if chart image is available for this KPI
                    if (input.ChartImages != null && input.ChartImages.ContainsKey(kpi.KPIId))
                    {
                        var chartImage = input.ChartImages[kpi.KPIId];
                        if (!string.IsNullOrEmpty(chartImage))
                        {
                            // Embed base64 image
                            html.Append($"<div style='text-align:center; margin:20px 0;'>");
                            html.Append($"<img src='data:image/png;base64,{chartImage}' style='max-width:100%; height:auto; border:1px solid #e0e0e0;' />");
                            html.Append("</div>");
                        }
                        else
                        {
                            // Fallback to placeholder
                            html.Append($"<p style='color:#888; font-style:italic; text-align:center; padding:40px; background:#f5f5f5; border:1px dashed #ccc;'>[Chart visualization for {kpi.KPIName}]</p>");
                        }
                    }
                    else
                    {
                        // No chart image provided - show placeholder
                        html.Append($"<p style='color:#888; font-style:italic; text-align:center; padding:40px; background:#f5f5f5; border:1px dashed #ccc;'>[Chart visualization for {kpi.KPIName}]</p>");
                        html.Append("<p style='font-size:10px; color:#888;'>Note: For interactive charts, please use the web-based KPI dashboard.</p>");
                    }
                }
            }

            html.Append(@"
    </div>
</body>
</html>");

            return await Task.FromResult(html.ToString());
        }

        private string GetReportTypeName(string reportType)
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

        private string FormatValue(decimal value, string metric)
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
    }
}
