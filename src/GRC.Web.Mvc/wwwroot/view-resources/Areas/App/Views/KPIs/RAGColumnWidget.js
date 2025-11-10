/**
 * RAGColumnWidget.js
 * RAG (Red-Amber-Green) Column Chart Widget
 * Shows KPI performance with color-coded columns based on target achievement
 * Uses Highcharts for rendering
 */

(function ($) {
    app.widgets.Widgets_KPI_RAGColumnStats = function () {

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
                'KPIId': $('#Fdl-' + _widgetGuid).val(),
                'StartDate': parseDate($('#Fdp-' + _widgetGuid).val(), 0),
                'EndDate': parseDate($('#Fdp-' + _widgetGuid).val(), 1),
                'Frequency': $('#Fdf-' + _widgetGuid).val() || 'Monthly'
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

            _kpiService.getKPIChartDataV2({
                kpiId: parseInt(filters.KPIId),
                chartType: 'column',
                startDate: filters.StartDate,
                endDate: filters.EndDate,
                frequency: filters.Frequency,
                drilldownLevel: 'Month',
                showTarget: true,
                showAverage: false,
                showDataLabels: true
            }).done(function(result) {
                renderRAGChart(result);
                hideLoading();
            }).fail(function(error) {
                showError('Failed to load KPI data: ' + (error.message || 'Unknown error'));
                hideLoading();
            });
        }.bind(this);

        /**
         * Render RAG column chart
         */
        function renderRAGChart(data) {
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
                var targetValue = data.targetValue || 0;

                // Apply RAG colors based on target achievement
                var seriesData = [];
                if (data.series && data.series[0] && data.series[0].data) {
                    seriesData = data.series[0].data.map(function(point) {
                        var value = point[1]; // [timestamp, value]
                        var color;

                        if (targetValue > 0) {
                            var achievement = (value / targetValue) * 100;

                            if (achievement >= 100) {
                                color = '#22C55E'; // Green - Target met or exceeded
                            } else if (achievement >= 80) {
                                color = '#F59E0B'; // Amber - Close to target (80-99%)
                            } else {
                                color = '#EF4444'; // Red - Below target (<80%)
                            }
                        } else {
                            color = '#6B7280'; // Gray - No target set
                        }

                        return {
                            y: value,
                            color: color
                        };
                    });
                }

                // Create RAG column chart
                _chart = Highcharts.chart(containerId, {
                    chart: {
                        type: 'column',
                        height: 400
                    },
                    title: {
                        text: data.kpiName || 'RAG Column Chart',
                        style: {
                            fontSize: '18px',
                            fontWeight: '600',
                            color: '#1f2937'
                        }
                    },
                    subtitle: {
                        text: 'Color-coded by target achievement: <span style="color:#22C55E">â– </span> Green (â‰¥100%) | <span style="color:#F59E0B">â– </span> Amber (80-99%) | <span style="color:#EF4444">â– </span> Red (<80%)',
                        useHTML: true
                    },
                    xAxis: {
                        categories: data.categories || [],
                        crosshair: true
                    },
                    yAxis: {
                        min: 0,
                        title: {
                            text: data.metric || 'Value'
                        },
                        plotLines: targetValue > 0 ? [{
                            value: targetValue,
                            color: '#22C55E',
                            width: 2,
                            dashStyle: 'ShortDash',
                            label: {
                                text: 'Target: ' + KPIChartService.formatValue(targetValue, data.metric),
                                align: 'right',
                                style: {
                                    color: '#22C55E',
                                    fontWeight: '600'
                                }
                            },
                            zIndex: 5
                        }] : []
                    },
                    legend: {
                        enabled: false
                    },
                    tooltip: {
                        formatter: function() {
                            var achievement = targetValue > 0 ? ((this.y / targetValue) * 100).toFixed(1) : 'N/A';
                            var status = '';

                            if (targetValue > 0) {
                                if (achievement >= 100) {
                                    status = '<span style="color:#22C55E">â— Green - Target Achieved</span>';
                                } else if (achievement >= 80) {
                                    status = '<span style="color:#F59E0B">â— Amber - Near Target</span>';
                                } else {
                                    status = '<span style="color:#EF4444">â— Red - Below Target</span>';
                                }
                            }

                            return '<b>' + this.x + '</b><br/>' +
                                   'Value: <b>' + KPIChartService.formatValue(this.y, data.metric) + '</b><br/>' +
                                   (targetValue > 0 ? 'Achievement: <b>' + achievement + '%</b><br/>' : '') +
                                   status;
                        },
                        useHTML: true
                    },
                    plotOptions: {
                        column: {
                            colorByPoint: true,
                            borderRadius: 4,
                            dataLabels: {
                                enabled: data.showDataLabels || true,
                                format: '{y}',
                                style: {
                                    fontSize: '11px',
                                    fontWeight: '600',
                                    textOutline: 'none'
                                }
                            }
                        }
                    },
                    series: [{
                        name: 'Actual',
                        data: seriesData
                    }],
                    credits: {
                        enabled: false
                    },
                    exporting: {
                        enabled: true
                    }
                });

                $('#Name-' + _widgetGuid).text(data.kpiName + ' (RAG)');

            } catch (error) {
                console.error('Error creating RAG chart:', error);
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
                '<p class="text-muted">Loading RAG chart...</p>' +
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
