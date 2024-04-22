using DevExpress.DashboardCommon;
using DevExpress.DashboardWeb;
using DevExpress.XtraCharts;
using DevExpress.XtraReports.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GRC.Web.Areas.App
{
    public class ChartLineOptionsExtension {
        readonly static string PropertyName = "DashStyleProperty";

        public static void UpdateExportControl(CustomExportWebEventArgs e) {
            foreach(var keyValue in e.GetPrintableControls()) {
                ChartDashboardItem chartItem = e.GetDashboardItem(keyValue.Key) as ChartDashboardItem;
                if(keyValue.Value is XRChart && chartItem != null) {
                    ChartContext chartContext = e.GetChartContext(keyValue.Key);
                    UpdateChart(chartItem, chartContext);
                }
            }
        }
        static void UpdateChart(ChartDashboardItem chartItem, ChartContext context) {
            foreach(var series in GetAllTargetChartSeries(chartItem).Where(s => s.CustomProperties[PropertyName] != null)) {
                var customPropertyValue = series.CustomProperties[PropertyName];
                DashStyle dashStyle;
                if(Enum.TryParse(customPropertyValue, true, out dashStyle)) {
                    foreach(var chartSeries in context.GetControlSeries(series)) {
                        LineSeriesView view = chartSeries.View as LineSeriesView;
                        if(view != null)
                            view.LineStyle.DashStyle = dashStyle;
                    }
                }
            }
        }
        static IEnumerable<SimpleSeries> GetAllTargetChartSeries(ChartDashboardItem chartItem) {
            SimpleSeriesType[] supportedTypes = new SimpleSeriesType[] {
                SimpleSeriesType.Line,
                SimpleSeriesType.StackedLine,
                SimpleSeriesType.FullStackedLine,
                SimpleSeriesType.StepLine,
                SimpleSeriesType.Spline
            };
            return chartItem.Panes.SelectMany(p => p.Series).OfType<SimpleSeries>().Where(series => supportedTypes.Contains(series.SeriesType));
        }
    }
}
