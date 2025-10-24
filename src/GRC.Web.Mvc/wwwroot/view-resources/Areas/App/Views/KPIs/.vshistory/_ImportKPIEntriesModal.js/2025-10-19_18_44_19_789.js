/**
 * KPI Historical Trend Charts with Drill-down
 * PRIORITY 4.1: Interactive time-series charts using Highcharts
 */

(function ($) {
    app.modals.KPITrendChartModal = function () {
        var _modalManager;
        var _kpIsService = abp.services.app.kPIs;
        var _currentKPIId;
        var _chart;
        var _drilldownStack = [];
        var _currentLevel = 'Year'; // Year, Quarter, Month, Week, Day

        this.init = function (modalManager) {
            _modalManager = modalManager;
            var kpiId = $('#KPIIdForTrendChart').val();
            if (kpiId) {
                _currentKPIId = parseInt(kpiId);
                loadChartData('Year');
            }
        };

        // Load chart data for specified time period
        function loadChartData(level, fromDate, toDate) {
            abp.ui.setBusy('#trendChartContainer');

            var params = {
                kpiId: _currentKPIId,
                level: level,
                fromDate: fromDate || getDefaultFromDate(level),
                toDate: toDate || new Date()
            };

            _kpIsService.getKPITrendData(params).done(function (result) {
                renderChart(result, level);
                abp.ui.clearBusy('#trendChartContainer');
            }).fail(function (error) {
                abp.ui.clearBusy('#trendChartContainer');
                abp.message.error('Failed to load trend data: ' + error.message);
            });
        }

        // Get default from date based on level
        function getDefaultFromDate(level) {
            var date = new Date();
            switch (level) {
                case 'Year': return new Date(date.getFullYear() - 5, 0, 1);
                case 'Quarter': return new Date(date.getFullYear() - 2, 0, 1);
                case 'Month': return new Date(date.getFullYear() - 1, 0, 1);
                case 'Week': return new Date(date.getFullYear(), date.getMonth() - 3, 1);
                case 'Day': return new Date(date.getFullYear(), date.getMonth(), 1);
                default: return new Date(date.getFullYear() - 1, 0, 1);
            }
        }

        // Render Highcharts chart
        function renderChart(data, level) {
            _currentLevel = level;

            var chartConfig = {
                chart: {
                    type: $('#chartTypeSelector').val() || 'line',
                    zoomType: 'x',
                    height: 500
                },
                title: {
                    text: data.kpiName + ' - ' + level + ' Trend'
                },
                subtitle: {
                    text: 'Click on data points to drill down'
                },
                xAxis: {
                    type: 'datetime',
                    title: { text: 'Time Period' },
                    labels: {
                        formatter: function () {
                            return Highcharts.dateFormat(getDateFormat(level), this.value);
                        }
                    }
                },
                yAxis: {
                    title: { text: data.unit || 'Value' },
                    plotLines: [
                        {
                            value: data.targetValue,
                            color: 'green',
                            dashStyle: 'shortdash',
                            width: 2,
                            label: {
                                text: 'Target: ' + data.targetValue,
                                align: 'right',
                                style: { color: 'green' }
                            }
                        }
                    ]
                },
                tooltip: {
                    shared: true,
                    crosshairs: true,
                    formatter: function () {
                        var tooltip = '<b>' + Highcharts.dateFormat(getDateFormat(level), this.x) + '</b><br/>';
                        this.points.forEach(function (point) {
                            tooltip += '<span style="color:' + point.color + '">\u25CF</span> ' +
                                point.series.name + ': <b>' + point.y.toFixed(2) + '</b><br/>';
                        });
                        return tooltip;
                    }
                },
                plotOptions: {
                    series: {
                        cursor: 'pointer',
                        point: {
                            events: {
                                click: function (e) {
                                    drillDown(e.point, level);
                                }
                            }
                        },
                        marker: {
                            enabled: true,
                            radius: 4
                        }
                    }
                },
                series: [
                    {
                        name: 'Actual',
                        data: data.actualValues,
                        color: '#3498db',
                        zones: [
                            { value: data.targetValue * 0.8, color: '#e74c3c' }, // Red below 80%
                            { value: data.targetValue, color: '#f39c12' },      // Orange 80-100%
                            { color: '#2ecc71' }                                  // Green above target
                        ]
                    },
                    {
                        name: 'Target',
                        data: data.targetValues,
                        color: '#2ecc71',
                        dashStyle: 'shortdot'
                    }
                ],
                legend: {
                    enabled: true,
                    align: 'center'
                },
                credits: { enabled: false },
                exporting: {
                    enabled: true,
                    buttons: {
                        contextButton: {
                            menuItems: [
                                'downloadPNG',
                                'downloadJPEG',
                                'downloadPDF',
                                'downloadSVG',
                                'separator',
                                'downloadCSV',
                                'downloadXLS'
                            ]
                        }
                    }
                }
            };

            _chart = Highcharts.chart('trendChartContainer', chartConfig);

            // Update breadcrumb
            updateBreadcrumb(level);
        }

        // Drill down to next level
        function drillDown(point, currentLevel) {
            var nextLevel = getNextLevel(currentLevel);
            if (!nextLevel) {
                abp.notify.info('Already at most detailed level');
                return;
            }

            // Save current state to stack
            _drilldownStack.push({
                level: currentLevel,
                fromDate: getDefaultFromDate(currentLevel),
                toDate: new Date()
            });

            // Get date range for selected point
            var pointDate = new Date(point.x);
            var dateRange = getDateRangeForPoint(pointDate, nextLevel);

            loadChartData(nextLevel, dateRange.from, dateRange.to);
        }

        // Drill up to previous level
        this.drillUp = function () {
            if (_drilldownStack.length === 0) {
                abp.notify.info('Already at top level');
                return;
            }

            var previousState = _drilldownStack.pop();
            loadChartData(previousState.level, previousState.fromDate, previousState.toDate);
        };

        // Get next drill-down level
        function getNextLevel(currentLevel) {
            var levels = ['Year', 'Quarter', 'Month', 'Week', 'Day'];
            var currentIndex = levels.indexOf(currentLevel);
            return currentIndex < levels.length - 1 ? levels[currentIndex + 1] : null;
        }

        // Get date format for level
        function getDateFormat(level) {
            switch (level) {
                case 'Year': return '%Y';
                case 'Quarter': return 'Q%q %Y';
                case 'Month': return '%b %Y';
                case 'Week': return 'Week %W, %Y';
                case 'Day': return '%e %b %Y';
                default: return '%Y-%m-%d';
            }
        }

        // Get date range for clicked point
        function getDateRangeForPoint(pointDate, nextLevel) {
            var from = new Date(pointDate);
            var to = new Date(pointDate);

            switch (nextLevel) {
                case 'Quarter':
                    var quarter = Math.floor(from.getMonth() / 3);
                    from = new Date(from.getFullYear(), quarter * 3, 1);
                    to = new Date(from.getFullYear(), quarter * 3 + 3, 0);
                    break;
                case 'Month':
                    from = new Date(from.getFullYear(), from.getMonth(), 1);
                    to = new Date(from.getFullYear(), from.getMonth() + 1, 0);
                    break;
                case 'Week':
                    var day = from.getDay();
                    from.setDate(from.getDate() - day);
                    to = new Date(from);
                    to.setDate(to.getDate() + 6);
                    break;
                case 'Day':
                    to = from;
                    break;
            }

            return { from: from, to: to };
        }

        // Update breadcrumb navigation
        function updateBreadcrumb(level) {
            var breadcrumb = '<ol class="breadcrumb">';
            breadcrumb += '<li class="breadcrumb-item"><a href="javascript:void(0)" onclick="resetToYear()">Year</a></li>';

            if (level !== 'Year') {
                var levels = ['Quarter', 'Month', 'Week', 'Day'];
                var currentIndex = levels.indexOf(level);

                for (var i = 0; i <= currentIndex; i++) {
                    var isActive = (i === currentIndex);
                    breadcrumb += '<li class="breadcrumb-item' + (isActive ? ' active' : '') + '">';
                    if (!isActive) {
                        breadcrumb += '<a href="javascript:void(0)">' + levels[i] + '</a>';
                    } else {
                        breadcrumb += levels[i];
                    }
                    breadcrumb += '</li>';
                }
            }

            breadcrumb += '</ol>';
            $('#chartBreadcrumb').html(breadcrumb);
        }

        // Reset to year view
        window.resetToYear = function () {
            _drilldownStack = [];
            loadChartData('Year');
        };

        // Change chart type
        this.changeChartType = function (type) {
            if (_chart) {
                _chart.update({
                    chart: { type: type }
                });
            }
        };

        // Compare with another KPI
        this.compareWithKPI = function (compareKPIId) {
            if (!compareKPIId) return;

            var params = {
                kpiId: compareKPIId,
                level: _currentLevel,
                fromDate: getDefaultFromDate(_currentLevel),
                toDate: new Date()
            };

            _kpIsService.getKPITrendData(params).done(function (result) {
                // Add comparison series to chart
                _chart.addSeries({
                    name: result.kpiName + ' (Comparison)',
                    data: result.actualValues,
                    color: '#9b59b6',
                    dashStyle: 'dash'
                });
            });
        };

        // Export chart data
        this.exportData = function (format) {
            if (!_chart) return;

            switch (format) {
                case 'png':
                    _chart.exportChart({ type: 'image/png' });
                    break;
                case 'pdf':
                    _chart.exportChart({ type: 'application/pdf' });
                    break;
                case 'csv':
                    _chart.downloadCSV();
                    break;
                case 'excel':
                    _chart.downloadXLS();
                    break;
            }
        };

        // Add annotation to chart
        this.addAnnotation = function (text, date) {
            if (!_chart) return;

            _chart.addAnnotation({
                labels: [{
                    point: { x: date.getTime(), y: _chart.yAxis[0].toValue(100) },
                    text: text
                }]
            });
        };
    };
})(jQuery);

// Make resetToYear globally accessible
var _trendChartModal;
$(document).ready(function () {
    window.resetToYear = function () {
        if (_trendChartModal) {
            _trendChartModal.drillUp();
            while (_trendChartModal._drilldownStack && _trendChartModal._drilldownStack.length > 0) {
                _trendChartModal.drillUp();
            }
        }
    };
});
