/**
 * ColumnChartWidget.js
 * Column/Bar chart widget with drill-down support for KPI Dashboard V2
 * Uses KPIChartService for rendering
 */

(function ($) {
    app.widgets.Widgets_KPI_ColumnChartV2 = function () {

        var _widgetBase = app.widgets.widgetBase.create();
        var _kpiService = abp.services.app.kPIs;
        var _permissions = abp.auth;

        // Instance variables
        var _chart = null;
        var _widgetGuid = null;
        var _currentDrilldownLevel = 'Month';
        var _drilldownContext = null;
        var _kpiId = null;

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
         * Get filter configuration from widget settings
         */
        this.getFilters = function () {
            return {
                'KPIId': $('#Fdl-' + _widgetGuid).val(),
                'ChartType': 'column',
                'StartDate': parseDate($('#Fdp-' + _widgetGuid).val(), 0),
                'EndDate': parseDate($('#Fdp-' + _widgetGuid).val(), 1),
                'Frequency': $('#Fdf-' + _widgetGuid).val() || 'Monthly',
                'ShowTarget': $('#ShowTarget-' + _widgetGuid).length ? $('#ShowTarget-' + _widgetGuid).is(':checked') : true,
                'ShowAverage': $('#ShowAverage-' + _widgetGuid).length ? $('#ShowAverage-' + _widgetGuid).is(':checked') : false,
                'ShowDataLabels': $('#ShowDataLabels-' + _widgetGuid).length ? $('#ShowDataLabels-' + _widgetGuid).is(':checked') : true,
                'DrilldownLevel': _currentDrilldownLevel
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

            if (!filters.StartDate || !filters.EndDate) {
                showMessage('Please select a valid date range', 'warning');
                return;
            }

            showLoading();

            // Call backend API
            _kpiService.getKPIChartDataV2({
                kpiId: parseInt(_kpiId),
                chartType: 'column',
                startDate: filters.StartDate,
                endDate: filters.EndDate,
                frequency: filters.Frequency,
                drilldownLevel: filters.DrilldownLevel,
                drilldownContext: _drilldownContext,
                showTarget: filters.ShowTarget,
                showAverage: filters.ShowAverage,
                showCumulative: false,
                showDataLabels: filters.ShowDataLabels
            }).done(function (result) {
                renderChart(result);
                hideLoading();
            }).fail(function (error) {
                var errorMessage = error.message || 'Failed to load chart data';
                showError('Error loading chart: ' + errorMessage);
                hideLoading();
            });
        }.bind(this);

        /**
         * Render chart using KPIChartService
         */
        function renderChart(data) {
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
                // Create new chart using KPIChartService
                _chart = KPIChartService.createColumnChart(containerId, data, {
                    chart: {
                        height: 400
                    },
                    plotOptions: {
                        column: {
                            colorByPoint: false, // Use series colors instead of individual colors
                            borderWidth: 0,
                            borderRadius: 4,
                            dataLabels: {
                                enabled: data.showDataLabels || false
                            }
                        }
                    },
                    onDrilldown: handleDrilldown
                });

                // Update widget title with KPI name
                if (data.kpiName) {
                    $('#Name-' + _widgetGuid).text(data.kpiName);
                }

            } catch (e) {
                console.error('Error creating chart:', e);
                showError('Failed to render chart: ' + e.message);
            }
        }

        /**
         * Handle drill-down navigation
         */
        function handleDrilldown(drilldownId, callback) {
            var filters = this.getFilters();

            // Determine next drill-down level
            var nextLevel = getNextDrilldownLevel(_currentDrilldownLevel);

            if (nextLevel === _currentDrilldownLevel) {
                // Already at deepest level
                abp.notify.info('Already at the most detailed level');
                return;
            }

            // Update current level and context
            _currentDrilldownLevel = nextLevel;
            _drilldownContext = drilldownId;

            // Load drill-down data
            _kpiService.getKPIChartDataV2({
                kpiId: parseInt(_kpiId),
                chartType: 'column',
                startDate: filters.StartDate,
                endDate: filters.EndDate,
                frequency: filters.Frequency,
                drilldownLevel: nextLevel,
                drilldownContext: drilldownId,
                showTarget: filters.ShowTarget,
                showAverage: filters.ShowAverage,
                showDataLabels: filters.ShowDataLabels
            }).done(function (result) {
                // Return drill-down series data
                if (result.series && result.series.length > 0) {
                    callback({
                        name: result.kpiName + ' - ' + drilldownId,
                        data: result.series[0].data,
                        color: KPIChartService.colorPalette.primary,
                        type: 'column'
                    });
                }
            }).fail(function () {
                abp.notify.error('Failed to load drill-down data');
            });
        }.bind(this);

        /**
         * Get next drill-down level
         */
        function getNextDrilldownLevel(currentLevel) {
            var levels = ['Year', 'Quarter', 'Month', 'Week', 'Day'];
            var currentIndex = levels.indexOf(currentLevel);

            if (currentIndex === -1) return 'Month'; // Default
            if (currentIndex >= levels.length - 1) return currentLevel; // Already at deepest

            return levels[currentIndex + 1];
        }

        /**
         * Parse date from date range picker
         */
        function parseDate(dateRange, index) {
            if (!dateRange) return null;

            var parts = dateRange.split('-');
            if (parts.length !== 2) return null;

            var dateStr = parts[index].trim();

            // Try parsing with moment
            var date = moment(dateStr, 'DD/MM/YYYY');
            if (!date.isValid()) {
                date = moment(dateStr, 'MM/DD/YYYY');
            }

            return date.isValid() ? date.format('YYYY-MM-DD') : null;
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
                '<p class="text-muted">Loading chart data...</p>' +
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
            _currentDrilldownLevel = 'Month';
            _drilldownContext = null;
            loadChartData();
        };

        /**
         * Cleanup on widget destroy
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
