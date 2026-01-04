/**
 * KPIChartService.js
 * Reusable Highcharts service for KPI dashboards
 * Matches SimpleKPI.com functionality and styling
 *
 * Features:
 * - Line, Column, Area, Gauge, Pie charts
 * - Interactive drill-down (Year â†’ Quarter â†’ Month â†’ Week â†’ Day)
 * - Target and average plot lines
 * - Plot bands for above/below target zones
 * - Comparison charts (2 KPIs side-by-side)
 * - Export to PNG/PDF/Excel
 * - Responsive design
 * - Professional color palette
 */

var KPIChartService = (function () {
    'use strict';

    // ========================================
    // CONFIGURATION
    // ========================================

    /**
     * Color palette matching SimpleKPI.com
     */
    var colorPalette = {
        primary: '#3B82F6',      // Blue (Actual data)
        success: '#22C55E',      // Green (Target, Above target)
        danger: '#EF4444',       // Red (Below target)
        warning: '#F59E0B',      // Orange (Warning zone)
        secondary: '#8B5CF6',    // Purple (Comparison KPI)
        info: '#06B6D4',         // Cyan (Average line)
        gray: '#6B7280',         // Gray (Neutral)
        lightGray: '#E5E7EB',    // Light gray (Backgrounds)
        darkGray: '#374151'      // Dark gray (Text)
    };

    /**
     * Base Highcharts configuration
     */
    var baseConfig = {
        chart: {
            backgroundColor: '#FFFFFF',
            borderRadius: 8,
            style: {
                fontFamily: '-apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, "Helvetica Neue", Arial, sans-serif'
            },
            spacing: [20, 20, 20, 20]
        },
        credits: {
            enabled: false
        },
        exporting: {
            enabled: true,
            buttons: {
                contextButton: {
                    menuItems: [
                        'viewFullscreen',
                        'separator',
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
        },
        title: {
            style: {
                fontSize: '18px',
                fontWeight: '600',
                color: colorPalette.darkGray
            }
        },
        subtitle: {
            style: {
                fontSize: '14px',
                color: colorPalette.gray
            }
        },
        legend: {
            enabled: true,
            align: 'center',
            verticalAlign: 'bottom',
            itemStyle: {
                fontSize: '13px',
                fontWeight: '400',
                color: colorPalette.darkGray
            },
            itemHoverStyle: {
                color: colorPalette.primary
            }
        },
        tooltip: {
            shared: true,
            backgroundColor: 'rgba(255, 255, 255, 0.95)',
            borderColor: colorPalette.lightGray,
            borderRadius: 8,
            shadow: true,
            style: {
                fontSize: '13px'
            }
        },
        plotOptions: {
            series: {
                animation: {
                    duration: 800
                },
                dataLabels: {
                    style: {
                        fontSize: '12px',
                        fontWeight: '500',
                        textOutline: 'none'
                    }
                }
            }
        },
        responsive: {
            rules: [{
                condition: {
                    maxWidth: 500
                },
                chartOptions: {
                    legend: {
                        align: 'center',
                        verticalAlign: 'bottom',
                        layout: 'horizontal'
                    },
                    yAxis: {
                        labels: {
                            align: 'left',
                            x: 0,
                            y: -5
                        },
                        title: {
                            text: null
                        }
                    },
                    subtitle: {
                        text: null
                    },
                    credits: {
                        enabled: false
                    }
                }
            }]
        }
    };

    // ========================================
    // HELPER FUNCTIONS
    // ========================================

    /**
     * Deep merge two objects
     */
    function mergeConfig(target, source) {
        return $.extend(true, {}, target, source);
    }

    /**
     * Format value with metric suffix/prefix
     */
    function formatValue(value, metric) {
        if (value === null || value === undefined) return 'N/A';

        var formatted = parseFloat(value).toLocaleString(undefined, {
            minimumFractionDigits: 0,
            maximumFractionDigits: 2
        });

        // Currency symbols (prefix)
        if (metric === '$' || metric === 'â‚¬' || metric === 'Â£' || metric === 'Â¥') {
            return metric + formatted;
        }

        // Currency codes (suffix)
        if (metric === 'USD' || metric === 'EUR' || metric === 'GBP') {
            return formatted + ' ' + metric;
        }

        // Percentage (suffix)
        if (metric === '%') {
            return formatted + metric;
        }

        // Other metrics (suffix with space)
        if (metric) {
            return formatted + ' ' + metric;
        }

        return formatted;
    }

    /**
     * Build plot lines (Target, Average)
     */
    function buildPlotLines(options) {
        var plotLines = [];

        // Target line (green dashed)
        if (options.showTarget && options.targetValue !== null && options.targetValue !== undefined) {
            plotLines.push({
                value: options.targetValue,
                color: colorPalette.success,
                width: 2,
                dashStyle: 'ShortDash',
                label: {
                    text: 'Target: ' + formatValue(options.targetValue, options.metric),
                    align: 'right',
                    style: {
                        color: colorPalette.success,
                        fontWeight: '600'
                    }
                },
                zIndex: 5
            });
        }

        // Average line (blue dotted)
        if (options.showAverage && options.averageValue !== null && options.averageValue !== undefined) {
            plotLines.push({
                value: options.averageValue,
                color: colorPalette.info,
                width: 2,
                dashStyle: 'Dot',
                label: {
                    text: 'Average: ' + formatValue(options.averageValue, options.metric),
                    align: 'left',
                    style: {
                        color: colorPalette.info,
                        fontWeight: '600'
                    }
                },
                zIndex: 5
            });
        }

        return plotLines;
    }

    /**
     * Build plot bands (Above/Below target zones)
     */
    function buildPlotBands(options) {
        var plotBands = [];

        if (options.showTarget && options.targetValue !== null && options.targetValue !== undefined && options.yAxisMax) {
            // Above target (light green zone)
            plotBands.push({
                from: options.targetValue,
                to: options.yAxisMax,
                color: 'rgba(34, 197, 94, 0.1)', // Light green
                label: {
                    text: 'Above Target',
                    style: {
                        color: colorPalette.success,
                        fontSize: '11px'
                    }
                }
            });

            // Below target (light red zone)
            plotBands.push({
                from: options.yAxisMin || 0,
                to: options.targetValue,
                color: 'rgba(239, 68, 68, 0.1)', // Light red
                label: {
                    text: 'Below Target',
                    style: {
                        color: colorPalette.danger,
                        fontSize: '11px'
                    }
                }
            });
        }

        return plotBands;
    }

    /**
     * Build tooltip formatter
     */
    function buildTooltipFormatter(metric, chartType) {
        return function () {
            var tooltip = '<b>' + (this.key || this.x) + '</b><br/>';

            if (chartType === 'pie') {
                tooltip += this.point.name + ': <b>' + formatValue(this.y, metric) + '</b> (' + this.percentage.toFixed(1) + '%)';
            } else {
                var points = this.points || [this.point];
                points.forEach(function (point) {
                    tooltip += '<span style="color:' + point.color + '">\u25CF</span> ' +
                        point.series.name + ': <b>' + formatValue(point.y, metric) + '</b><br/>';
                });
            }

            return tooltip;
        };
    }

    /**
     * Build drill-down event handler
     */
    function buildDrilldownHandler(containerId, kpiId, onDrilldown) {
        return function (e) {
            if (!e.seriesOptions) {
                var chart = this;

                // Show loading
                chart.showLoading('Loading drill-down data...');

                // Call user-provided callback
                if (typeof onDrilldown === 'function') {
                    onDrilldown(e.point.drilldown, function (seriesData) {
                        chart.hideLoading();
                        chart.addSeriesAsDrilldown(e.point, seriesData);
                    });
                } else {
                    chart.hideLoading();
                }
            }
        };
    }

    // ========================================
    // CHART CREATION METHODS
    // ========================================

    /**
     * Create Line Chart
     * @param {string} containerId - Container element ID
     * @param {object} data - Chart data from backend (KPIHighchartsDataDto)
     * @param {object} customOptions - Custom Highcharts options
     * @returns {Highcharts.Chart} Chart instance
     */
    function createLineChart(containerId, data, customOptions) {
        customOptions = customOptions || {};

        var config = mergeConfig(baseConfig, {
            chart: {
                type: 'line',
                zoomType: 'x'
            },
            title: {
                text: data.kpiName || 'KPI Line Chart'
            },
            subtitle: {
                text: data.description || ''
            },
            xAxis: {
                categories: data.categories || [],
                crosshair: true,
                labels: {
                    style: {
                        fontSize: '12px'
                    }
                }
            },
            yAxis: {
                title: {
                    text: data.metric || 'Value',
                    style: {
                        fontSize: '13px',
                        fontWeight: '600'
                    }
                },
                min: data.yAxisMin,
                max: data.yAxisMax,
                plotLines: buildPlotLines({
                    showTarget: data.showTarget,
                    targetValue: data.targetValue,
                    showAverage: data.showAverage,
                    averageValue: data.averageValue,
                    metric: data.metric
                }),
                plotBands: buildPlotBands({
                    showTarget: data.showTarget,
                    targetValue: data.targetValue,
                    yAxisMin: data.yAxisMin,
                    yAxisMax: data.yAxisMax
                }),
                labels: {
                    formatter: function () {
                        return formatValue(this.value, data.metric);
                    }
                }
            },
            tooltip: {
                formatter: buildTooltipFormatter(data.metric, 'line')
            },
            plotOptions: {
                line: {
                    marker: {
                        enabled: true,
                        radius: 4
                    },
                    lineWidth: 3
                }
            },
            series: data.series || [],
            drilldown: {
                series: data.drilldownSeries || []
            }
        });

        // Merge custom options
        config = mergeConfig(config, customOptions);

        // Add drill-down handler if enabled
        if (data.enableDrilldown && customOptions.onDrilldown) {
            config.chart.events = config.chart.events || {};
            config.chart.events.drilldown = buildDrilldownHandler(containerId, data.kpiId, customOptions.onDrilldown);
        }

        return Highcharts.chart(containerId, config);
    }

    /**
     * Create Column Chart
     * @param {string} containerId - Container element ID
     * @param {object} data - Chart data from backend (KPIHighchartsDataDto)
     * @param {object} customOptions - Custom Highcharts options
     * @returns {Highcharts.Chart} Chart instance
     */
    function createColumnChart(containerId, data, customOptions) {
        customOptions = customOptions || {};

        var config = mergeConfig(baseConfig, {
            chart: {
                type: 'column'
            },
            title: {
                text: data.kpiName || 'KPI Column Chart'
            },
            subtitle: {
                text: data.description || ''
            },
            xAxis: {
                categories: data.categories || [],
                crosshair: true,
                labels: {
                    style: {
                        fontSize: '12px'
                    }
                }
            },
            yAxis: {
                title: {
                    text: data.metric || 'Value',
                    style: {
                        fontSize: '13px',
                        fontWeight: '600'
                    }
                },
                min: data.yAxisMin,
                max: data.yAxisMax,
                plotLines: buildPlotLines({
                    showTarget: data.showTarget,
                    targetValue: data.targetValue,
                    showAverage: data.showAverage,
                    averageValue: data.averageValue,
                    metric: data.metric
                }),
                plotBands: buildPlotBands({
                    showTarget: data.showTarget,
                    targetValue: data.targetValue,
                    yAxisMin: data.yAxisMin,
                    yAxisMax: data.yAxisMax
                }),
                labels: {
                    formatter: function () {
                        return formatValue(this.value, data.metric);
                    }
                }
            },
            tooltip: {
                formatter: buildTooltipFormatter(data.metric, 'column')
            },
            plotOptions: {
                column: {
                    borderRadius: 4,
                    dataLabels: {
                        enabled: data.showDataLabels || false,
                        formatter: function () {
                            return formatValue(this.y, data.metric);
                        }
                    }
                }
            },
            series: data.series || [],
            drilldown: {
                series: data.drilldownSeries || []
            }
        });

        // Merge custom options
        config = mergeConfig(config, customOptions);

        // Add drill-down handler if enabled
        if (data.enableDrilldown && customOptions.onDrilldown) {
            config.chart.events = config.chart.events || {};
            config.chart.events.drilldown = buildDrilldownHandler(containerId, data.kpiId, customOptions.onDrilldown);
        }

        return Highcharts.chart(containerId, config);
    }

    /**
     * Create Gauge Chart
     * @param {string} containerId - Container element ID
     * @param {object} data - Chart data (simplified format for gauge)
     * @param {object} customOptions - Custom Highcharts options
     * @returns {Highcharts.Chart} Chart instance
     */
    function createGaugeChart(containerId, data, customOptions) {
        customOptions = customOptions || {};

        var currentValue = data.currentValue || 0;
        var targetValue = data.targetValue || 100;
        var maxValue = data.maxValue || (targetValue * 1.5);

        // Calculate performance percentage
        var performancePercent = targetValue > 0 ? (currentValue / targetValue) * 100 : 0;

        var config = mergeConfig(baseConfig, {
            chart: {
                type: 'gauge',
                plotBackgroundColor: null,
                plotBackgroundImage: null,
                plotBorderWidth: 0,
                plotShadow: false,
                height: customOptions.height || '80%'
            },
            title: {
                text: data.kpiName || 'KPI Gauge'
            },
            pane: {
                startAngle: -150,
                endAngle: 150,
                background: [{
                    backgroundColor: colorPalette.lightGray,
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
                minorTickColor: colorPalette.gray,
                tickPixelInterval: 30,
                tickWidth: 2,
                tickPosition: 'inside',
                tickLength: 10,
                tickColor: colorPalette.darkGray,
                labels: {
                    step: 2,
                    rotation: 'auto',
                    formatter: function () {
                        return formatValue(this.value, data.metric);
                    }
                },
                title: {
                    text: data.metric || 'Value',
                    y: 20
                },
                plotBands: [{
                    from: 0,
                    to: targetValue * 0.7,
                    color: colorPalette.danger // Red zone
                }, {
                    from: targetValue * 0.7,
                    to: targetValue,
                    color: colorPalette.warning // Orange zone
                }, {
                    from: targetValue,
                    to: maxValue,
                    color: colorPalette.success // Green zone
                }]
            },
            series: [{
                name: 'Value',
                data: [currentValue],
                tooltip: {
                    valueSuffix: ' ' + (data.metric || '')
                },
                dataLabels: {
                    format: '<div style="text-align:center">' +
                        '<span style="font-size:25px">{y}</span><br/>' +
                        '<span style="font-size:12px;opacity:0.4">' + (data.metric || '') + '</span>' +
                        '</div>'
                },
                dial: {
                    radius: '80%',
                    backgroundColor: colorPalette.primary,
                    baseWidth: 12,
                    baseLength: '0%',
                    rearLength: '0%'
                },
                pivot: {
                    backgroundColor: colorPalette.primary,
                    radius: 6
                }
            }]
        });

        // Merge custom options
        config = mergeConfig(config, customOptions);

        return Highcharts.chart(containerId, config);
    }

    /**
     * Create Area Chart
     * @param {string} containerId - Container element ID
     * @param {object} data - Chart data from backend (KPIHighchartsDataDto)
     * @param {object} customOptions - Custom Highcharts options
     * @returns {Highcharts.Chart} Chart instance
     */
    function createAreaChart(containerId, data, customOptions) {
        customOptions = customOptions || {};

        var config = mergeConfig(baseConfig, {
            chart: {
                type: 'area',
                zoomType: 'x'
            },
            title: {
                text: data.kpiName || 'KPI Area Chart'
            },
            subtitle: {
                text: data.description || ''
            },
            xAxis: {
                categories: data.categories || [],
                crosshair: true
            },
            yAxis: {
                title: {
                    text: data.metric || 'Value'
                },
                min: data.yAxisMin,
                max: data.yAxisMax,
                plotLines: buildPlotLines({
                    showTarget: data.showTarget,
                    targetValue: data.targetValue,
                    showAverage: data.showAverage,
                    averageValue: data.averageValue,
                    metric: data.metric
                }),
                labels: {
                    formatter: function () {
                        return formatValue(this.value, data.metric);
                    }
                }
            },
            tooltip: {
                formatter: buildTooltipFormatter(data.metric, 'area')
            },
            plotOptions: {
                area: {
                    fillOpacity: 0.3,
                    marker: {
                        enabled: true,
                        radius: 3
                    }
                }
            },
            series: data.series || []
        });

        config = mergeConfig(config, customOptions);
        return Highcharts.chart(containerId, config);
    }

    /**
     * Create Pie Chart
     * @param {string} containerId - Container element ID
     * @param {object} data - Chart data (simplified for pie)
     * @param {object} customOptions - Custom Highcharts options
     * @returns {Highcharts.Chart} Chart instance
     */
    function createPieChart(containerId, data, customOptions) {
        customOptions = customOptions || {};

        var config = mergeConfig(baseConfig, {
            chart: {
                type: 'pie'
            },
            title: {
                text: data.kpiName || 'KPI Distribution'
            },
            tooltip: {
                formatter: buildTooltipFormatter(data.metric, 'pie')
            },
            plotOptions: {
                pie: {
                    allowPointSelect: true,
                    cursor: 'pointer',
                    dataLabels: {
                        enabled: true,
                        format: '<b>{point.name}</b>: {point.percentage:.1f} %'
                    },
                    showInLegend: true
                }
            },
            series: [{
                name: data.kpiName || 'Value',
                colorByPoint: true,
                data: data.pieData || []
            }]
        });

        config = mergeConfig(config, customOptions);
        return Highcharts.chart(containerId, config);
    }

    // ========================================
    // PUBLIC API
    // ========================================

    return {
        // Chart creation methods
        createLineChart: createLineChart,
        createColumnChart: createColumnChart,
        createGaugeChart: createGaugeChart,
        createAreaChart: createAreaChart,
        createPieChart: createPieChart,

        // Utility methods
        formatValue: formatValue,
        colorPalette: colorPalette,

        // Configuration
        baseConfig: baseConfig
    };

})();
