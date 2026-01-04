/**
 * MultipleKPISeriesWidget.js
 * Multiple KPI Series Widget - Shows multiple KPIs as separate series on one chart
 * Uses Highcharts for rendering
 */

(function ($) {
    app.widgets.Widgets_KPI_MultipleKPIStats = function () {

        var _widgetBase = app.widgets.widgetBase.create();
        var _kpiService = abp.services.app.kPIs;
        var _chart = null;
        var _widgetGuid = null;

        /**
         * Initialize widget
         */
        this.init = function (widgetManager) {
            _widgetBase.init(widgetManager);
            _widgetGuid = widgetManager.getWidgetId();

            setTimeout(function () {
                loadChartData();
            }, 100);
        };

        /**
         * Get filter configuration
         */
        this.getFilters = function () {
            return {
                'KPIIds': $('#Fdl-' + _widgetGuid).val(), // Multiple KPIs
                'StartDate': parseDate($('#Fdp-' + _widgetGuid).val(), 0),
                'EndDate': parseDate($('#Fdp-' + _widgetGuid).val(), 1),
                'Frequency': $('#Fdf-' + _widgetGuid).val() || 'Monthly',
                'ChartType': $('#Ctv-' + _widgetGuid).val() || 'line'
            };
        };

        /**
         * Load chart data
         */
        var loadChartData = function () {
            var filters = this.getFilters();
            var kpiIds = filters.KPIIds;

            if (!kpiIds || kpiIds.length === 0) {
                showMessage('Please configure this widget by selecting KPIs', 'info');
                return;
            }

            var kpiIdArray = Array.isArray(kpiIds) ? kpiIds : kpiIds.split(',').map(function(id) { return parseInt(id.trim()); });

            showLoading();

            // Load multiple KPIs
            var promises = kpiIdArray.map(function(kpiId) {
                return _kpiService.getKPIChartDataV2({
                    kpiId: kpiId,
                    chartType: filters.ChartType,
                    startDate: filters.StartDate,
                    endDate: filters.EndDate,
                    frequency: filters.Frequency,
                    drilldownLevel: 'Month',
                    showTarget: false,
                    showAverage: false
                });
            });

            $.when.apply($, promises).done(function() {
                var results = arguments.length === 1 ? [arguments[0]] : Array.prototype.map.call(arguments, function(arg) { return arg[0]; });
                renderMultiSeriesChart(results, filters.ChartType);
                hideLoading();
            }).fail(function(error) {
                showError('Failed to load KPI data: ' + (error.message || 'Unknown error'));
                hideLoading();
            });
        }.bind(this);

        /**
         * Render multi-series chart
         */
        function renderMultiSeriesChart(kpiDataArray, chartType) {
            var containerId = 'ChartContainer_' + _widgetGuid;
            var container = $('#' + containerId);

            if (container.length === 0) {
                console.error('Chart container not found: ' + containerId);
                return;
            }

            if (_chart) {
                try {
                    _chart.destroy();
                } catch (e) {
                    console.warn('Error destroying chart:', e);
                }
                _chart = null;
            }

            container.empty();

            try {
                // Prepare multi-series data
                var categories = kpiDataArray[0].categories || [];
                var series = [];
                var yAxisConfig = [];
                var colors = ['#3B82F6', '#22C55E', '#F59E0B', '#EF4444', '#8B5CF6', '#06B6D4'];

                kpiDataArray.forEach(function(kpiData, index) {
                    // Add series
                    series.push({
                        name: kpiData.kpiName,
                        type: chartType,
                        yAxis: index, // Separate Y-axis for each KPI
                        data: kpiData.series && kpiData.series[0] ? kpiData.series[0].data.map(function(point) {
                            return point[1];
                        }) : [],
                        color: colors[index % colors.length],
                        tooltip: {
                            valueSuffix: ' ' + (kpiData.metric || '')
                        }
                    });

                    // Add Y-axis configuration
                    yAxisConfig.push({
                        title: {
                            text: kpiData.kpiName,
                            style: {
                                color: colors[index % colors.length]
                            }
                        },
                        labels: {
                            format: '{value}' + (kpiData.metric || ''),
                            style: {
                                color: colors[index % colors.length]
                            }
                        },
                        opposite: index % 2 !== 0 // Alternate sides
                    });
                });

                // Create multi-series chart
                _chart = Highcharts.chart(containerId, {
                    chart: {
                        type: chartType,
                        height: 400,
                        zoomType: 'xy'
                    },
                    title: {
                        text: 'Multiple KPI Comparison',
                        style: {
                            fontSize: '18px',
                            fontWeight: '600',
                            color: '#1f2937'
                        }
                    },
                    xAxis: {
                        categories: categories,
                        crosshair: true
                    },
                    yAxis: yAxisConfig,
                    legend: {
                        align: 'center',
                        verticalAlign: 'bottom',
                        layout: 'horizontal'
                    },
                    tooltip: {
                        shared: false
                    },
                    plotOptions: {
                        line: {
                            marker: {
                                enabled: true,
                                radius: 4
                            },
                            lineWidth: 2
                        },
                        column: {
                            borderRadius: 4
                        },
                        area: {
                            fillOpacity: 0.3,
                            marker: {
                                enabled: true,
                                radius: 3
                            }
                        }
                    },
                    series: series,
                    credits: {
                        enabled: false
                    },
                    exporting: {
                        enabled: true
                    }
                });

                $('#Name-' + _widgetGuid).text('Multi-KPI Comparison (' + kpiDataArray.length + ')');

            } catch (error) {
                console.error('Error creating multi-series chart:', error);
                showError('Failed to render chart: ' + error.message);
            }
        }

        /**
         * Helper functions
         */
        function parseDate(dateRange, index) {
            if (!dateRange) return null;
            var parts = dateRange.split('-');
            if (parts.length !== 2) return null;
            var dateStr = parts[index].trim();
            var date = moment(dateStr, 'DD/MM/YYYY');
            if (!date.isValid()) {
                date = moment(dateStr, 'MM/DD/YYYY');
            }
            return date.isValid() ? date.format('YYYY-MM-DD') : null;
        }

        function showLoading() {
            var container = $('#ChartContainer_' + _widgetGuid);
            container.html(
                '<div class="text-center p-5" style="min-height: 300px; display: flex; align-items: center; justify-content: center;">' +
                '<div>' +
                '<i class="fas fa-spinner fa-spin fa-3x text-primary mb-3"></i>' +
                '<p class="text-muted">Loading multi-series chart...</p>' +
                '</div>' +
                '</div>'
            );
        }

        function hideLoading() {
            // Chart rendering will replace loading
        }

        function showMessage(message, type) {
            type = type || 'info';
            var alertClass = 'alert-' + type;
            var icon = type === 'info' ? 'fa-info-circle' : 'fa-exclamation-triangle';

            var container = $('#ChartContainer_' + _widgetGuid);
            container.html(
                '<div class="alert ' + alertClass + ' text-center" style="margin: 50px 20px;">' +
                '<i class="fas ' + icon + ' fa-2x mb-2"></i>' +
                '<p class="mb-0">' + message + '</p>' +
                '</div>'
            );
        }

        function showError(message) {
            var container = $('#ChartContainer_' + _widgetGuid);
            container.html(
                '<div class="alert alert-danger text-center" style="margin: 50px 20px;">' +
                '<i class="fas fa-exclamation-circle fa-2x mb-2"></i>' +
                '<p class="mb-0">' + message + '</p>' +
                '<button class="btn btn-sm btn-outline-danger mt-3" onclick="location.reload()">Reload</button>' +
                '</div>'
            );
            abp.notify.error(message);
        }

        this.refresh = function () {
            loadChartData();
        };

        this.destroy = function () {
            if (_chart) {
                try {
                    _chart.destroy();
                } catch (e) {
                    console.warn('Error destroying chart on cleanup:', e);
                }
                _chart = null;
            }
        };
    };
})(jQuery);
