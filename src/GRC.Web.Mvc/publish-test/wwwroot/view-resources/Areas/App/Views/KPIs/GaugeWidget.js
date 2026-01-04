/**
 * GaugeWidget.js
 * Gauge chart widget for real-time KPI status display
 * Uses KPIChartService for rendering
 */

(function ($) {
    app.widgets.Widgets_KPI_GaugeV2 = function () {

        var _widgetBase = app.widgets.widgetBase.create();
        var _kpiService = abp.services.app.kPIs;
        var _permissions = abp.auth;

        // Instance variables
        var _chart = null;
        var _widgetGuid = null;
        var _kpiId = null;
        var _refreshInterval = null;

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

            // Optional: Auto-refresh every 5 minutes
            // Uncomment to enable real-time updates
            // _refreshInterval = setInterval(loadChartData, 5 * 60 * 1000);
        };

        /**
         * Get filter configuration from widget settings
         */
        this.getFilters = function () {
            return {
                'KPIId': $('#Fdl-' + _widgetGuid).val()
            };
        };

        /**
         * Load chart data from backend
         */
        var loadChartData = function () {
            var filters = this.getFilters();

            _kpiId = filters.KPIId;

            // Validate required fields
            if (!_kpiId) {
                showMessage('Please configure this widget by selecting a KPI', 'info');
                return;
            }

            showLoading();

            // Get KPI with latest entry data
            _kpiService.getKPIForChart(parseInt(_kpiId)).done(function (result) {
                processGaugeData(result);
                hideLoading();
            }).fail(function (error) {
                var errorMessage = error.message || 'Failed to load KPI data';
                showError('Error loading gauge: ' + errorMessage);
                hideLoading();
            });
        }.bind(this);

        /**
         * Process KPI data and render gauge
         */
        function processGaugeData(result) {
            if (!result || !result.kpi) {
                showError('Invalid KPI data received');
                return;
            }

            var kpi = result.kpi;

            // Get latest actual value from entries
            var currentValue = 0;
            if (kpi.kpiEntries && kpi.kpiEntries.length > 0) {
                // Sort by entry date descending and get the latest
                var sortedEntries = kpi.kpiEntries.sort(function (a, b) {
                    return new Date(b.entryDate) - new Date(a.entryDate);
                });
                currentValue = sortedEntries[0].dataValue || 0;
            }

            // Get target value
            var targetValue = kpi.targetValue || 100;

            // Calculate max value for gauge scale
            var maxValue = Math.max(currentValue * 1.2, targetValue * 1.5);

            // Build gauge data
            var gaugeData = {
                kpiName: kpi.name,
                description: kpi.description,
                currentValue: currentValue,
                targetValue: targetValue,
                maxValue: maxValue,
                metric: getMetricDisplay(kpi.metric, kpi.metricName)
            };

            renderGauge(gaugeData);
        }

        /**
         * Render gauge using KPIChartService
         */
        function renderGauge(data) {
            var containerId = 'ChartContainer_' + _widgetGuid;
            var container = $('#' + containerId);

            if (container.length === 0) {
                console.error('Chart container not found: ' + containerId);
                return;
            }

            // Destroy existing chart instance
            if (_chart) {
                try {
                    _chart.destroy();
                } catch (e) {
                    console.warn('Error destroying chart:', e);
                }
                _chart = null;
            }

            // Ensure container is ready
            container.empty();

            try {
                // Create gauge using KPIChartService
                _chart = KPIChartService.createGaugeChart(containerId, data, {
                    chart: {
                        height: 350
                    }
                });

                // Update widget title with KPI name
                if (data.kpiName) {
                    $('#Name-' + _widgetGuid).text(data.kpiName);
                }

                // Add performance indicator below gauge
                addPerformanceIndicator(data);

            } catch (e) {
                console.error('Error creating gauge:', e);
                showError('Failed to render gauge: ' + e.message);
            }
        }

        /**
         * Add performance indicator below gauge
         */
        function addPerformanceIndicator(data) {
            var performancePercent = data.targetValue > 0
                ? (data.currentValue / data.targetValue) * 100
                : 0;

            var statusClass = 'success';
            var statusIcon = 'fa-check-circle';
            var statusText = 'On Target';

            if (performancePercent < 70) {
                statusClass = 'danger';
                statusIcon = 'fa-exclamation-circle';
                statusText = 'Below Target';
            } else if (performancePercent < 100) {
                statusClass = 'warning';
                statusIcon = 'fa-exclamation-triangle';
                statusText = 'Near Target';
            } else if (performancePercent > 100) {
                statusClass = 'success';
                statusIcon = 'fa-trophy';
                statusText = 'Exceeding Target';
            }

            var indicatorHtml =
                '<div class="text-center mt-3 p-3 bg-light rounded">' +
                '<div class="row">' +
                '<div class="col-4">' +
                '<small class="text-muted">Current</small><br/>' +
                '<strong>' + KPIChartService.formatValue(data.currentValue, data.metric) + '</strong>' +
                '</div>' +
                '<div class="col-4">' +
                '<small class="text-muted">Target</small><br/>' +
                '<strong>' + KPIChartService.formatValue(data.targetValue, data.metric) + '</strong>' +
                '</div>' +
                '<div class="col-4">' +
                '<small class="text-muted">Performance</small><br/>' +
                '<strong class="text-' + statusClass + '">' +
                '<i class="fas ' + statusIcon + '"></i> ' +
                performancePercent.toFixed(1) + '%' +
                '</strong>' +
                '</div>' +
                '</div>' +
                '<div class="mt-2">' +
                '<span class="badge1 badge-' + statusClass + '">' + statusText + '</span>' +
                '</div>' +
                '</div>';

            $('#ChartContainer_' + _widgetGuid).append(indicatorHtml);
        }

        /**
         * Get metric display string
         */
        function getMetricDisplay(metric, metricName) {
            if (!metric) return '';

            var metricMap = {
                1: '%',
                2: '$',
                3: 'â‚¬',
                4: 'Â£',
                5: 'Â¥',
                6: 'USD',
                7: 'EUR',
                8: 'GBP',
                9: 'dollars',
                10: 'euros',
                11: 'pounds',
                12: 'answers',
                13: 'articles',
                14: 'clients',
                15: 'items',
                16: 'meetings',
                17: 'NPS',
                18: 'people',
                19: 'persons',
                20: 'posts',
                21: 'projects',
                22: 'signups',
                23: 'trials',
                24: 'visitors',
                25: metricName || ''
            };

            return metricMap[metric] || '';
        }

        /**
         * Show loading indicator
         */
        function showLoading() {
            var container = $('#ChartContainer_' + _widgetGuid);
            container.html(
                '<div class="text-center p-5" style="min-height: 300px; display: flex; align-items: center; justify-content: center;">' +
                '<div>' +
                '<i class="fas fa-spinner fa-spin fa-3x text-primary mb-3"></i>' +
                '<p class="text-muted">Loading gauge...</p>' +
                '</div>' +
                '</div>'
            );
        }

        /**
         * Hide loading (chart will replace it)
         */
        function hideLoading() {
            // Chart rendering will replace the loading indicator
        }

        /**
         * Show info/warning message
         */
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

        /**
         * Show error message
         */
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
         * Refresh widget data
         */
        this.refresh = function () {
            loadChartData();
        };

        /**
         * Cleanup on widget destroy
         */
        this.destroy = function () {
            // Clear refresh interval
            if (_refreshInterval) {
                clearInterval(_refreshInterval);
                _refreshInterval = null;
            }

            // Destroy chart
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
