/**
 * StackedKPIWidget.js
 * Stacked KPI Chart Widget - Shows multiple KPIs stacked in columns
 * Uses Highcharts for rendering
 */

(function ($) {
    app.widgets.Widgets_KPI_StackedKPIStats = function () {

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

            // Load chart data on initialization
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
                'Frequency': $('#Fdf-' + _widgetGuid).val() || 'Monthly'
            };
        };

        /**
         * Load chart data from backend
         */
        var loadChartData = function () {
            var filters = this.getFilters();
            var kpiIds = filters.KPIIds;

            if (!kpiIds || kpiIds.length === 0) {
                showMessage('Please configure this widget by selecting KPIs', 'info');
                return;
            }

            // Parse KPI IDs (can be comma-separated string or array)
            var kpiIdArray = Array.isArray(kpiIds) ? kpiIds : kpiIds.split(',').map(function(id) { return parseInt(id.trim()); });

            showLoading();

            // Load multiple KPIs and stack them
            var promises = kpiIdArray.map(function(kpiId) {
                return _kpiService.getKPIChartDataV2({
                    kpiId: kpiId,
                    chartType: 'column',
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
                renderStackedChart(results);
                hideLoading();
            }).fail(function(error) {
                showError('Failed to load KPI data: ' + (error.message || 'Unknown error'));
                hideLoading();
            });
        }.bind(this);

        /**
         * Render stacked chart
         */
        function renderStackedChart(kpiDataArray) {
            var containerId = 'ChartContainer_' + _widgetGuid;
            var container = $('#' + containerId);

            if (container.length === 0) {
                console.error('Chart container not found: ' + containerId);
                return;
            }

            // Destroy existing chart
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
                // Prepare stacked chart data
                var categories = kpiDataArray[0].categories || [];
                var series = kpiDataArray.map(function(kpiData) {
                    return {
                        name: kpiData.kpiName,
                        data: kpiData.series && kpiData.series[0] ? kpiData.series[0].data.map(function(point) {
                            return point[1]; // Extract value from [timestamp, value]
                        }) : [],
                        color: kpiData.series && kpiData.series[0] ? kpiData.series[0].color : null
                    };
                });

                // Create stacked column chart
                _chart = Highcharts.chart(containerId, {
                    chart: {
                        type: 'column',
                        height: 400
                    },
                    title: {
                        text: 'Stacked KPI Chart',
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
                    yAxis: {
                        min: 0,
                        title: {
                            text: 'Values'
                        },
                        stackLabels: {
                            enabled: true,
                            style: {
                                fontWeight: 'bold',
                                color: 'gray'
                            }
                        }
                    },
                    legend: {
                        align: 'center',
                        verticalAlign: 'bottom'
                    },
                    tooltip: {
                        headerFormat: '<b>{point.x}</b><br/>',
                        pointFormat: '{series.name}: {point.y}<br/>Total: {point.stackTotal}'
                    },
                    plotOptions: {
                        column: {
                            stacking: 'normal',
                            dataLabels: {
                                enabled: false
                            },
                            borderRadius: 4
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

                // Update widget title
                $('#Name-' + _widgetGuid).text('Stacked KPIs (' + kpiDataArray.length + ')');

            } catch (error) {
                console.error('Error creating stacked chart:', error);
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
                '<p class="text-muted">Loading stacked chart...</p>' +
                '</div>' +
                '</div>'
            );
        }

        function hideLoading() {
            // Chart rendering will replace the loading indicator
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

        /**
         * Refresh widget
         */
        this.refresh = function () {
            loadChartData();
        };

        /**
         * Cleanup
         */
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
