# KPI Widget Implementation Guide

## Quick Start (5 Minutes)

This guide shows how to create widgets using the new `KPIChartService.js`.

---

## Widget Template

### Basic Widget Structure

```javascript
(function ($) {
    app.widgets.Widgets_KPI_LineChartV2 = function () {

        var _widgetBase = app.widgets.widgetBase.create();
        var _kpiService = abp.services.app.kPIs;

        // Widget instance variables
        var _chart = null;
        var _widgetGuid = null;
        var _kpiId = null;
        var _currentLevel = 'Month';

        // Initialize widget
        this.init = function (widgetManager) {
            _widgetBase.init(widgetManager);
            _widgetGuid = widgetManager.getWidgetId();
        };

        // Get configuration filters
        this.getFilters = function () {
            return {
                'KPIId': $('#Fdl-' + _widgetGuid).val(),
                'ChartType': 'line',
                'StartDate': parseDate($('#Fdp-' + _widgetGuid).val(), 0),
                'EndDate': parseDate($('#Fdp-' + _widgetGuid).val(), 1),
                'Frequency': $('#Fdf-' + _widgetGuid).val() || 'Monthly',
                'ShowTarget': true,
                'ShowAverage': true,
                'DrilldownLevel': _currentLevel
            };
        };

        // Load chart data
        this.loadChartData = function () {
            var filters = this.getFilters();

            if (!filters.KPIId) {
                showMessage('Please configure widget: Select a KPI');
                return;
            }

            showLoading();

            _kpiService.getKPIChartDataV2({
                kpiId: parseInt(filters.KPIId),
                chartType: filters.ChartType,
                startDate: filters.StartDate,
                endDate: filters.EndDate,
                frequency: filters.Frequency,
                drilldownLevel: filters.DrilldownLevel,
                showTarget: filters.ShowTarget,
                showAverage: filters.ShowAverage
            }).done(function (result) {
                renderChart(result);
                hideLoading();
            }).fail(function (error) {
                showError('Failed to load chart: ' + error.message);
                hideLoading();
            });
        };

        // Render chart using KPIChartService
        function renderChart(data) {
            var containerId = 'ChartContainer_' + _widgetGuid;

            // Destroy existing chart
            if (_chart) {
                _chart.destroy();
                _chart = null;
            }

            // Create new chart
            _chart = KPIChartService.createLineChart(containerId, data, {
                onDrilldown: handleDrilldown
            });
        }

        // Handle drill-down navigation
        function handleDrilldown(drilldownId, callback) {
            var filters = this.getFilters();

            // Update drill-down level
            var nextLevel = getNextLevel(_currentLevel);
            _currentLevel = nextLevel;

            // Reload data for next level
            _kpiService.getKPIChartDataV2({
                kpiId: parseInt(filters.KPIId),
                chartType: filters.ChartType,
                drilldownLevel: nextLevel,
                drilldownContext: drilldownId, // e.g., specific year/quarter/month
                showTarget: filters.ShowTarget,
                showAverage: filters.ShowAverage
            }).done(function (result) {
                // Return series data to Highcharts
                callback({
                    name: result.kpiName + ' - ' + drilldownId,
                    data: result.series[0].data
                });
            });
        }

        // Helper: Get next drill-down level
        function getNextLevel(currentLevel) {
            var levels = ['Year', 'Quarter', 'Month', 'Week', 'Day'];
            var index = levels.indexOf(currentLevel);
            return index < levels.length - 1 ? levels[index + 1] : currentLevel;
        }

        // Helper: Parse date from date range picker
        function parseDate(dateRange, index) {
            if (!dateRange) return null;
            var parts = dateRange.split('-');
            if (parts.length !== 2) return null;
            var date = parts[index].trim();
            return moment(date, 'DD/MM/YYYY').format('YYYY-MM-DD');
        }

        // Helper: Show loading indicator
        function showLoading() {
            $('#' + _widgetGuid).find('.widget-body').html('<div class="text-center p-5"><i class="fas fa-spinner fa-spin fa-3x"></i></div>');
        }

        // Helper: Hide loading
        function hideLoading() {
            // Chart will replace loading indicator
        }

        // Helper: Show message
        function showMessage(message) {
            $('#' + _widgetGuid).find('.widget-body').html('<div class="alert alert-info">' + message + '</div>');
        }

        // Helper: Show error
        function showError(message) {
            $('#' + _widgetGuid).find('.widget-body').html('<div class="alert alert-danger">' + message + '</div>');
            abp.notify.error(message);
        }
    };
})(jQuery);
```

---

## Widget-Specific Implementations

### 1. Line Chart Widget (`LineChartWidget.js`)

**File**: `wwwroot/view-resources/Areas/App/Views/KPIs/LineChartWidget.js`

```javascript
(function ($) {
    app.widgets.Widgets_KPI_LineChartV2 = function () {
        var _widgetBase = app.widgets.widgetBase.create();
        var _kpiService = abp.services.app.kPIs;
        var _chart = null;
        var _widgetGuid = null;

        this.init = function (widgetManager) {
            _widgetBase.init(widgetManager);
            _widgetGuid = widgetManager.getWidgetId();
        };

        this.getFilters = function () {
            return {
                'KPIId': $('#Fdl-' + _widgetGuid).val(),
                'ChartType': 'line',
                'StartDate': parseDate($('#Fdp-' + _widgetGuid).val(), 0),
                'EndDate': parseDate($('#Fdp-' + _widgetGuid).val(), 1),
                'Frequency': $('#Fdf-' + _widgetGuid).val() || 'Monthly',
                'ShowTarget': $('#ShowTarget-' + _widgetGuid).is(':checked'),
                'ShowAverage': $('#ShowAverage-' + _widgetGuid).is(':checked')
            };
        };

        this.loadChartData = function () {
            var filters = this.getFilters();
            if (!filters.KPIId) {
                $('#ChartContainer_' + _widgetGuid).html('<div class="alert alert-info">Please select a KPI</div>');
                return;
            }

            _kpiService.getKPIChartDataV2({
                kpiId: parseInt(filters.KPIId),
                chartType: 'line',
                startDate: filters.StartDate,
                endDate: filters.EndDate,
                frequency: filters.Frequency,
                drilldownLevel: 'Month',
                showTarget: filters.ShowTarget,
                showAverage: filters.ShowAverage
            }).done(function (result) {
                if (_chart) _chart.destroy();
                _chart = KPIChartService.createLineChart('ChartContainer_' + _widgetGuid, result);
            });
        };

        function parseDate(dateRange, index) {
            if (!dateRange) return null;
            var parts = dateRange.split('-');
            return parts.length === 2 ? moment(parts[index].trim(), 'DD/MM/YYYY').format('YYYY-MM-DD') : null;
        }
    };
})(jQuery);
```

---

### 2. Column Chart Widget (`ColumnChartWidget.js`)

**File**: `wwwroot/view-resources/Areas/App/Views/KPIs/ColumnChartWidget.js`

```javascript
(function ($) {
    app.widgets.Widgets_KPI_ColumnChartV2 = function () {
        var _widgetBase = app.widgets.widgetBase.create();
        var _kpiService = abp.services.app.kPIs;
        var _chart = null;
        var _widgetGuid = null;

        this.init = function (widgetManager) {
            _widgetBase.init(widgetManager);
            _widgetGuid = widgetManager.getWidgetId();
        };

        this.getFilters = function () {
            return {
                'KPIId': $('#Fdl-' + _widgetGuid).val(),
                'ChartType': 'column',
                'StartDate': parseDate($('#Fdp-' + _widgetGuid).val(), 0),
                'EndDate': parseDate($('#Fdp-' + _widgetGuid).val(), 1),
                'Frequency': $('#Fdf-' + _widgetGuid).val() || 'Monthly',
                'ShowTarget': true,
                'ShowDataLabels': $('#ShowDataLabels-' + _widgetGuid).is(':checked')
            };
        };

        this.loadChartData = function () {
            var filters = this.getFilters();
            if (!filters.KPIId) return;

            _kpiService.getKPIChartDataV2({
                kpiId: parseInt(filters.KPIId),
                chartType: 'column',
                startDate: filters.StartDate,
                endDate: filters.EndDate,
                frequency: filters.Frequency,
                drilldownLevel: 'Month',
                showTarget: filters.ShowTarget,
                showDataLabels: filters.ShowDataLabels
            }).done(function (result) {
                if (_chart) _chart.destroy();
                _chart = KPIChartService.createColumnChart('ChartContainer_' + _widgetGuid, result);
            });
        };

        function parseDate(dateRange, index) {
            if (!dateRange) return null;
            var parts = dateRange.split('-');
            return parts.length === 2 ? moment(parts[index].trim(), 'DD/MM/YYYY').format('YYYY-MM-DD') : null;
        }
    };
})(jQuery);
```

---

### 3. Gauge Widget (`GaugeWidget.js`)

**File**: `wwwroot/view-resources/Areas/App/Views/KPIs/GaugeWidget.js`

```javascript
(function ($) {
    app.widgets.Widgets_KPI_GaugeV2 = function () {
        var _widgetBase = app.widgets.widgetBase.create();
        var _kpiService = abp.services.app.kPIs;
        var _chart = null;
        var _widgetGuid = null;

        this.init = function (widgetManager) {
            _widgetBase.init(widgetManager);
            _widgetGuid = widgetManager.getWidgetId();
        };

        this.getFilters = function () {
            return {
                'KPIId': $('#Fdl-' + _widgetGuid).val()
            };
        };

        this.loadChartData = function () {
            var filters = this.getFilters();
            if (!filters.KPIId) return;

            // Get latest KPI entry
            _kpiService.getKPIForChart(parseInt(filters.KPIId)).done(function (result) {
                var kpi = result.kpi;

                // Get latest actual value
                var latestEntry = kpi.kpiEntries && kpi.kpiEntries.length > 0
                    ? kpi.kpiEntries[kpi.kpiEntries.length - 1]
                    : null;

                var currentValue = latestEntry ? latestEntry.dataValue : 0;
                var targetValue = kpi.targetValue || 100;

                var gaugeData = {
                    kpiName: kpi.name,
                    currentValue: currentValue,
                    targetValue: targetValue,
                    maxValue: targetValue * 1.5,
                    metric: getMetricDisplay(kpi.metric, kpi.metricName)
                };

                if (_chart) _chart.destroy();
                _chart = KPIChartService.createGaugeChart('ChartContainer_' + _widgetGuid, gaugeData);
            });
        };

        function getMetricDisplay(metric, metricName) {
            var metrics = {1: '%', 2: '$', 3: '€', 4: '£', 5: '¥', 25: metricName};
            return metrics[metric] || '';
        }
    };
})(jQuery);
```

---

## Integration Steps

### Step 1: Add Highcharts Scripts to Layout

Edit: `src/GRC.Web.Mvc/Areas/App/Views/Layout/_Layout.cshtml`

```html
<!-- Add in <head> or before </body> -->
<script src="https://code.highcharts.com/highcharts.js"></script>
<script src="https://code.highcharts.com/highcharts-more.js"></script>
<script src="https://code.highcharts.com/modules/drilldown.js"></script>
<script src="https://code.highcharts.com/modules/exporting.js"></script>
<script src="https://code.highcharts.com/modules/export-data.js"></script>

<!-- Add KPIChartService -->
<script src="~/view-resources/Areas/App/Views/KPIs/KPIChartService.js"></script>
```

---

### Step 2: Create Widget View

Example: `src/GRC.Web.Mvc/Areas/App/Views/Widgets/LineChartV2/LineChartV2.cshtml`

```html
@model GRC.Web.Areas.App.Models.Common.Modals.WidgetViewModalViewModel

<div class="kt-portlet kt-portlet--height-fluid">
    <div class="kt-portlet__head">
        <div class="kt-portlet__head-label">
            <h3 class="kt-portlet__head-title">
                <span id="Name-@Model.WidgetId">@Model.WidgetName</span>
            </h3>
        </div>
        <div class="kt-portlet__head-toolbar">
            <a href="javascript:void(0)" class="btn btn-sm btn-icon btn-clean" title="Configure">
                <i class="la la-cog"></i>
            </a>
        </div>
    </div>
    <div class="kt-portlet__body widget-body">
        <div id="ChartContainer_@Model.WidgetId" style="width: 100%; height: 400px;"></div>
    </div>
</div>

@section Scripts {
    <script src="~/view-resources/Areas/App/Views/KPIs/LineChartWidget.js"></script>
}
```

---

### Step 3: Register Widget

Edit: `src/GRC.Web.Mvc/Areas/App/Startup/DashboardCustomization/Definitions/GRCDashboardDefinitions.cs`

```csharp
public static class GRCDashboardDefinitions
{
    public static class Widgets
    {
        // Add new widget definitions
        public static class KPI
        {
            public const string LineChartV2 = "Widgets_KPI_LineChartV2";
            public const string ColumnChartV2 = "Widgets_KPI_ColumnChartV2";
            public const string GaugeV2 = "Widgets_KPI_GaugeV2";
        }
    }
}
```

---

## Testing

### Test Line Chart:
```javascript
// In browser console
var testData = {
    kpiName: 'Test Revenue',
    metric: '$',
    categories: ['Jan', 'Feb', 'Mar', 'Apr', 'May'],
    series: [{
        name: 'Actual',
        data: [15000, 18000, 22000, 19000, 25000],
        color: '#3B82F6'
    }],
    targetValue: 20000,
    showTarget: true
};

KPIChartService.createLineChart('testContainer', testData);
```

---

## Next Steps

1. ✅ **KPIChartService.js created** (this file)
2. ⏳ **Create 3 widget files** (Line, Column, Gauge)
3. ⏳ **Create widget views** (.cshtml files)
4. ⏳ **Update dashboard definition** (register widgets)
5. ⏳ **Create `_GetDashboardV2.cshtml`** (new dashboard view)
6. ⏳ **Add toggle mechanism** (switch between V1 and V2)

---

## Estimated Time

- Widget files: ~30 minutes (3 files × 10 min each)
- Widget views: ~20 minutes (3 views × 7 min each)
- Dashboard V2: ~30 minutes (copy + modify existing)
- Toggle mechanism: ~15 minutes
- Testing: ~30 minutes

**Total**: ~2 hours for complete Phase 2 frontend

---

## Need Help?

- Backend API documentation: `HIGHCHARTS_V2_IMPLEMENTATION_GUIDE.md`
- Progress tracking: `PHASE_2_PROGRESS_SUMMARY.md`
- KPIChartService source: `wwwroot/view-resources/Areas/App/Views/KPIs/KPIChartService.js`
