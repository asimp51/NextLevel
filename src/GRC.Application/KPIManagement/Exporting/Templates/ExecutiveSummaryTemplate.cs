using GRC.KPIManagement.Dtos;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GRC.KPIManagement.Exporting.Templates
{
    /// <summary>
    /// Executive Summary Template - High-level overview for executives
    /// Focus: Key metrics, overall performance, top highlights
    /// </summary>
    public class ExecutiveSummaryTemplate : BaseKPIReportTemplate
    {
        public override string TemplateName => "Executive Summary";
        public override string Description => "High-level KPI overview for executive leadership";

        /// <summary>
        /// Helper method to safely extract latest value from KPI data
        /// </summary>
        private decimal GetLatestValue(KPIHighchartsDataDto kpi)
        {
            var lastDataPoint = kpi.Series?.FirstOrDefault()?.Data?.LastOrDefault();
            if (lastDataPoint != null && lastDataPoint is object[] arr && arr.Length > 1)
            {
                return Convert.ToDecimal(arr[1]);
            }
            return 0;
        }

        public override async Task<string> GenerateHtml(ExportKPIReportToPdfInput input, KPIHighchartsDataDto[] kpiData)
        {
            var html = new StringBuilder();

            // HTML Header
            html.Append($@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <style>
        {GetCommonStyles()}
        .executive-summary {{ background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); color: white; padding: 40px; margin-bottom: 30px; border-radius: 10px; }}
        .executive-summary h1 {{ color: white; border-bottom: 2px solid rgba(255,255,255,0.3); }}
        .kpi-grid {{ display: grid; grid-template-columns: repeat(4, 1fr); gap: 15px; margin: 30px 0; }}
        .kpi-metric {{ background: white; padding: 20px; border-radius: 8px; text-align: center; box-shadow: 0 4px 6px rgba(0,0,0,0.1); }}
        .metric-label {{ font-size: 11px; color: #666; text-transform: uppercase; margin-bottom: 10px; }}
        .metric-value {{ font-size: 32px; font-weight: 700; color: #4572A7; margin-bottom: 5px; }}
        .metric-change {{ font-size: 12px; color: #666; }}
        .metric-up {{ color: #22C55E; }}
        .metric-down {{ color: #EF4444; }}
        .highlight-box {{ background: #fffbeb; border-left: 4px solid #F59E0B; padding: 20px; margin: 20px 0; }}
        .highlight-title {{ font-weight: 600; color: #92400E; margin-bottom: 10px; }}
    </style>
</head>
<body>
    <div class='container'>");

            // Executive Summary Header
            html.Append($@"
        <div class='executive-summary'>
            <h1>Executive Summary</h1>
            <p style='font-size:14px; margin-top:10px;'>
                {input.ReportTitle ?? "KPI Performance Report"}<br>
                Period: {input.StartDate:MMM dd, yyyy} - {input.EndDate:MMM dd, yyyy}
            </p>
        </div>");

            // Overall Performance Metrics
            var totalKPIs = kpiData.Length;
            var onTargetCount = kpiData.Count(k => {
                var latest = GetLatestValue(k);
                var target = k.TargetValue ?? 0;
                return target > 0 && (latest / target >= 1.0m);
            });
            var nearTargetCount = kpiData.Count(k => {
                var latest = GetLatestValue(k);
                var target = k.TargetValue ?? 0;
                return target > 0 && (latest / target >= 0.8m && latest / target < 1.0m);
            });
            var belowTargetCount = totalKPIs - onTargetCount - nearTargetCount;
            var averageAchievement = kpiData.Average(k => {
                var latest = GetLatestValue(k);
                var target = k.TargetValue ?? 0;
                return target > 0 ? (latest / target * 100) : 0;
            });

            html.Append($@"
        <h2>Overall Performance</h2>
        <div class='kpi-grid'>
            <div class='kpi-metric'>
                <div class='metric-label'>Total KPIs</div>
                <div class='metric-value'>{totalKPIs}</div>
                <div class='metric-change'>Monitored</div>
            </div>
            <div class='kpi-metric'>
                <div class='metric-label'>On Target</div>
                <div class='metric-value' style='color:#22C55E;'>{onTargetCount}</div>
                <div class='metric-change'>{(totalKPIs > 0 ? (decimal)onTargetCount / totalKPIs * 100 : 0):F0}% Achieved</div>
            </div>
            <div class='kpi-metric'>
                <div class='metric-label'>Near Target</div>
                <div class='metric-value' style='color:#F59E0B;'>{nearTargetCount}</div>
                <div class='metric-change'>80-100% Target</div>
            </div>
            <div class='kpi-metric'>
                <div class='metric-label'>Below Target</div>
                <div class='metric-value' style='color:#EF4444;'>{belowTargetCount}</div>
                <div class='metric-change'>< 80% Target</div>
            </div>
        </div>");

            // Performance Summary
            html.Append($@"
        <div class='info-box'>
            <div class='info-row'>
                <span class='info-label'>Average Achievement:</span>
                <span class='info-value' style='font-size:18px; font-weight:600;'>{averageAchievement:F1}%</span>
            </div>
            <div class='info-row' style='margin-top:10px;'>
                <span class='info-label'>Performance Status:</span>
                <span class='info-value'>{GetRAGBadge((decimal)averageAchievement)}</span>
            </div>
        </div>");

            // Top Performers
            var topPerformers = kpiData
                .Select(k => new {
                    KPI = k,
                    Achievement = k.TargetValue > 0
                        ? (GetLatestValue(k) / k.TargetValue.Value * 100)
                        : 0
                })
                .OrderByDescending(x => x.Achievement)
                .Take(3)
                .ToList();

            if (topPerformers.Any())
            {
                html.Append(@"
        <h2>Top Performing KPIs</h2>
        <div class='highlight-box' style='border-color:#22C55E; background:#f0fdf4;'>
            <div class='highlight-title' style='color:#166534;'>Exceeding Expectations</div>
            <ul style='margin-left:20px;'>");

                foreach (var item in topPerformers)
                {
                    var kpi = item.KPI;
                    html.Append($@"
                <li style='margin:10px 0;'>
                    <strong>{GetKPINameLink(kpi.KPIName, kpi.KPIId, input.BaseUrl)}</strong> -
                    Achievement: <span style='color:#22C55E; font-weight:600;'>{item.Achievement:F1}%</span>
                </li>");
                }

                html.Append(@"
            </ul>
        </div>");
            }

            // Bottom Performers (Areas of Concern)
            var bottomPerformers = kpiData
                .Select(k => new {
                    KPI = k,
                    Achievement = k.TargetValue > 0
                        ? (GetLatestValue(k) / k.TargetValue.Value * 100)
                        : 0
                })
                .OrderBy(x => x.Achievement)
                .Take(3)
                .ToList();

            if (bottomPerformers.Any())
            {
                html.Append(@"
        <h2>Areas Requiring Attention</h2>
        <div class='highlight-box' style='border-color:#EF4444; background:#fef2f2;'>
            <div class='highlight-title' style='color:#991b1b;'>Below Target Performance</div>
            <ul style='margin-left:20px;'>");

                foreach (var item in bottomPerformers)
                {
                    var kpi = item.KPI;
                    html.Append($@"
                <li style='margin:10px 0;'>
                    <strong>{GetKPINameLink(kpi.KPIName, kpi.KPIId, input.BaseUrl)}</strong> -
                    Achievement: <span style='color:#EF4444; font-weight:600;'>{item.Achievement:F1}%</span>
                </li>");
                }

                html.Append(@"
            </ul>
        </div>");
            }

            // KPI Summary Cards (High-level only)
            html.Append(@"
        <h2 style='page-break-before:always;'>Key Performance Indicators</h2>
        <div class='summary-cards'>");

            foreach (var kpi in kpiData)
            {
                var latestValue = GetLatestValue(kpi);
                var targetValue = kpi.TargetValue ?? 0;
                var achievement = targetValue > 0 ? (latestValue / targetValue * 100) : 0;

                html.Append($@"
            <div class='card'>
                <div class='card-title'>{GetKPINameLink(kpi.KPIName, kpi.KPIId, input.BaseUrl)}</div>
                <div class='card-value'>{FormatValue(latestValue, kpi.Metric)}</div>
                <div class='card-subtitle'>
                    Target: {FormatValue(targetValue, kpi.Metric)} | {GetRAGBadge((decimal)achievement)}
                </div>
            </div>");
            }

            html.Append(@"
        </div>");

            // Closing
            html.Append(@"
    </div>
</body>
</html>");

            return await Task.FromResult(html.ToString());
        }
    }
}
