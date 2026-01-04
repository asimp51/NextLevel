/**
 * RAGGaugeWidget.js
 * RAG (Red-Amber-Green) Gauge Widget
 * Shows current KPI value as a gauge with RAG color zones
 * Uses Highcharts for rendering
 */

(function ($) {
    app.widgets.Widgets_KPI_RAGGaugeStats = function () {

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
                'KPIId': $('#Fdl-' + _widgetGuid).val()
            };
        };

        /**
         * Load chart data
         */
        var loadChartData = function () {
            var filters = this.getFilters();

            if (!filters.KPIId) {
                showMessage('Please configure this widget by selecting a KPI', 'info');
                return;
            }

            showLoading();

            // Get KPI with latest entry
            _kpiService.getKPIForChart(parseInt(filters.KPIId)).done(function (result) {
                processGaugeData(result);
                hideLoading();
            }).fail(function (error) {
                showError('Failed to load KPI data: ' + (error.message || 'Unknown error'));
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

            // Get latest actual value
            var currentValue = 0;
            if (kpi.kpiEntries && kpi.kpiEntries.length > 0) {
                var sortedEntries = kpi.kpiEntries.sort(function (a, b) {
                    return new Date(b.entryDate) - new Date(a.entryDate);
                });
                currentValue = sortedEntries[0].dataValue || 0;
            }

            // Get target value
            var targetValue = kpi.targetValue || 100;
            var maxValue = Math.max(currentValue * 1.2, targetValue * 1.2);

            // Build gauge data
            var gaugeData = {
                kpiName: kpi.name,
                description: kpi.description,
                currentValue: currentValue,
                targetValue: targetValue,
                maxValue: maxValue,
                metric: getMetricDisplay(kpi.metric, kpi.metricName)
            };

            renderRAGGauge(gaugeData);
        }

        /**
         * Render RAG gauge
         */
        function renderRAGGauge(data) {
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
                var targetValue = data.targetValue;
                var maxValue = data.maxValue;

                // Calculate RAG zones
                var redMax = targetValue * 0.8;      // 0-80% of target = Red
                var amberMax = targetValue;          // 80-100% of target = Amber
                // Above target = Green

                // Create RAG gauge
                _chart = Highcharts.chart(containerId, {
                    chart: {
                        type: 'gauge',
                        plotBackgroundColor: null,
                        plotBackgroundImage: null,
                        plotBorderWidth: 0,
                        plotShadow: false,
                        height: 350
                    },
                    title: {
                        text: data.kpiName || 'RAG Gauge',
                        style: {
                            fontSize: '18px',
                            fontWeight: '600',
                            color: '#1f2937'
                        }
                    },
                    pane: {
                        startAngle: -150,
                        endAngle: 150,
                        background: [{
                            backgroundColor: '#E5E7EB',
                            borderWidth: 0,
                            outerRadius: '109%'
                        }]
                    },
                    yAxis: {
                        min: 0,
                        max: maxValue,
                        minorTickInterval: 'auto',
                        minorTickWidth: 1,
                        minorTickLength: 10,
                        minorTickPosition: 'inside',
                        minorTickColor: '#666',
                        tickPixelInterval: 30,
                        tickWidth: 2,
                        tickPosition: 'inside',
                        tickLength: 10,
                        tickColor: '#333',
                        labels: {
                            step: 2,
                            rotation: 'auto',
                            formatter: function () {
                                return KPIChartService.formatValue(this.value, data.metric);
                            }
                        },
                        title: {
                            text: data.metric || 'Value',
                            y: 20,
                            style: {
                                fontSize: '13px',
                                fontWeight: '600'
                            }
                        },
                        plotBands: [{
                            from: 0,
                            to: redMax,
                            color: '#EF4444', // Red zone
                            thickness: 30
                        }, {
                            from: redMax,
                            to: amberMax,
                            color: '#F59E0B', // Amber zone
                            thickness: 30
                        }, {
                            from: amberMax,
                            to: maxValue,
                            color: '#22C55E', // Green zone
                            thickness: 30
                        }]
                    },
                    series: [{
                        name: 'Value',
                        data: [data.currentValue],
                        tooltip: {
                            valueSuffix: ' ' + (data.metric || '')
                        },
                        dataLabels: {
                            format: '<div style="text-align:center">' +
                                '<span style="font-size:25px;font-weight:bold">{y}</span><br/>' +
                                '<span style="font-size:12px;opacity:0.6">' + (data.metric || '') + '</span>' +
                                '</div>',
                            useHTML: true,
                            borderWidth: 0
                        },
                        dial: {
                            radius: '80%',
                            backgroundColor: '#1f2937',
                            baseWidth: 12,
                            baseLength: '0%',
                            rearLength: '0%'
                        },
                        pivot: {
                            backgroundColor: '#1f2937',
                            radius: 6
                        }
                    }],
                    credits: {
                        enabled: false
                    },
                    exporting: {
                        enabled: true
                    }
                });

                // Add performance indicator
                addPerformanceIndicator(data);

                $('#Name-' + _widgetGuid).text(data.kpiName + ' (RAG Gauge)');

            } catch (error) {
                console.error('Error creating RAG gauge:', error);
                showError('Failed to render gauge: ' + error.message);
            }
        }

        /**
         * Add performance indicator below gauge
         */
        function addPerformanceIndicator(data) {
            var performancePercent = data.targetValue > 0 ? (data.currentValue / data.targetValue) * 100 : 0;

            var statusClass, statusIcon, statusText, ragColor;

            if (performancePercent >= 100) {
                statusClass = 'success';
                statusIcon = 'fa-check-circle';
                statusText = 'Target Achieved';
                ragColor = '#22C55E';
            } else if (performancePercent >= 80) {
                statusClass = 'warning';
                statusIcon = 'fa-exclamation-triangle';
                statusText = 'Near Target';
                ragColor = '#F59E0B';
            } else {
                statusClass = 'danger';
                statusIcon = 'fa-exclamation-circle';
                statusText = 'Below Target';
                ragColor = '#EF4444';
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
                '<small class="text-muted">Achievement</small><br/>' +
                '<strong style="color:' + ragColor + '">' + performancePercent.toFixed(1) + '%</strong>' +
                '</div>' +
                '</div>' +
                '<div class="mt-3">' +
                '<span class="badge1 badge-' + statusClass + ' p-2" style="font-size:13px;">' +
                '<i class="fas ' + statusIcon + ' mr-1"></i>' + statusText +
                '</span>' +
                '</div>' +
                '<div class="mt-2">' +
                '<small class="text-muted">RAG Status: ' +
                '<span style="color:#EF4444">â– </span> Red (0-80%) | ' +
                '<span style="color:#F59E0B">â– </span> Amber (80-100%) | ' +
                '<span style="color:#22C55E">â– </span> Green (>100%)' +
                '</small>' +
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
                1: '%', 2: '$', 3: 'â‚¬', 4: 'Â£', 5: 'Â¥',
                6: 'USD', 7: 'EUR', 8: 'GBP',
                9: 'dollars', 10: 'euros', 11: 'pounds',
                12: 'answers', 13: 'articles', 14: 'clients',
                15: 'items', 16: 'meetings', 17: 'NPS',
                18: 'people', 19: 'persons', 20: 'posts',
                21: 'projects', 22: 'signups', 23: 'trials',
                24: 'visitors', 25: metricName || ''
            };

            return metricMap[metric] || '';
        }

        /**
         * Helper functions
         */
        function showLoading() {
            var container = $('#ChartContainer_' + _widgetGuid);
            container.html(
                '<div class="text-center p-5" style="min-height: 300px; display: flex; align-items: center; justify-content: center;">' +
                '<div>' +
                '<i class="fas fa-spinner fa-spin fa-3x text-primary mb-3"></i>' +
                '<p class="text-muted">Loading RAG gauge...</p>' +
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
