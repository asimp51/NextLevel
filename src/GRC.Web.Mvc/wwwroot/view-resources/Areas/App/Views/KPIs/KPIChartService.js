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
     * Sanitize series data from backend before passing to Highcharts.
     * Fixes: null yAxis (error #18), [timestamp,value] → value for category charts,
     * and adds secondary yAxis config when yAxis:1 is used.
     */
    function sanitizeSeries(seriesArray, needsSecondaryAxis) {
        if (!seriesArray || !seriesArray.length) return [];

        var hasSecondaryAxis = false;

        for (var i = 0; i < seriesArray.length; i++) {
            var s = seriesArray[i];

            // Fix null yAxis (causes Highcharts error #18)
            if (s.yAxis === null || s.yAxis === undefined) {
                delete s.yAxis;
            } else if (s.yAxis === 1) {
                hasSecondaryAxis = true;
            }

            // Convert [timestamp, value] pairs to plain values for category-based charts
            if (s.data && s.data.length > 0 && Array.isArray(s.data[0])) {
                s.data = s.data.map(function (point) {
                    return Array.isArray(point) ? point[1] : point;
                });
            }
        }

        if (needsSecondaryAxis) {
            needsSecondaryAxis.value = hasSecondaryAxis;
        }

        return seriesArray;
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

        var needsSecondary = { value: false };
        var series = sanitizeSeries(data.series || [], needsSecondary);

        var yAxisConfig = [{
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
        }];

        if (needsSecondary.value) {
            yAxisConfig.push({
                title: { text: '' },
                opposite: true,
                labels: {
                    formatter: function () {
                        return formatValue(this.value, data.metric);
                    }
                }
            });
        }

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
            yAxis: yAxisConfig,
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
            series: series,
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

        var needsSecondary = { value: false };
        var series = sanitizeSeries(data.series || [], needsSecondary);

        var yAxisConfig = [{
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
        }];

        if (needsSecondary.value) {
            yAxisConfig.push({
                title: { text: '' },
                opposite: true,
                labels: {
                    formatter: function () {
                        return formatValue(this.value, data.metric);
                    }
                }
            });
        }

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
            yAxis: yAxisConfig,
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
            series: series,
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

        // For gauge, use latest actual value from series if currentValue not set
        var currentValue = data.currentValue || 0;
        if (!currentValue && data.series && data.series.length > 0 && data.series[0].data && data.series[0].data.length > 0) {
            var lastPoint = data.series[0].data[data.series[0].data.length - 1];
            currentValue = Array.isArray(lastPoint) ? lastPoint[1] : lastPoint;
        }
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

        var needsSecondary = { value: false };
        var series = sanitizeSeries(data.series || [], needsSecondary);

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
            series: series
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

    /**
     * Create Single KPI Widget
     * Big number display with sparkline and trend arrow (SimpleKPI style)
     * @param {string} containerId - Container element ID
     * @param {object} data - Chart data
     * @param {object} customOptions - Custom options
     * @returns {Highcharts.Chart} Chart instance
     */
    function createSingleKPIWidget(containerId, data, customOptions) {
        customOptions = customOptions || {};

        var series = data.series || [];
        var actualSeries = null;
        var sparkData = [];
        var currentValue = 0;
        var previousValue = 0;

        // Find the actual data series (not target)
        for (var i = 0; i < series.length; i++) {
            if (series[i].name && series[i].name.toLowerCase() !== 'target') {
                actualSeries = series[i];
                break;
            }
        }
        if (!actualSeries && series.length > 0) {
            actualSeries = series[0];
        }

        if (actualSeries && actualSeries.data && actualSeries.data.length > 0) {
            sparkData = actualSeries.data.map(function (v) {
                return Array.isArray(v) ? v[1] : (typeof v === 'number' ? v : parseFloat(v) || 0);
            });
            currentValue = sparkData[sparkData.length - 1];
            previousValue = sparkData.length > 1 ? sparkData[sparkData.length - 2] : currentValue;
        }

        if (data.currentValue !== undefined && data.currentValue !== null) {
            currentValue = data.currentValue;
        }

        var change = previousValue !== 0 ? ((currentValue - previousValue) / Math.abs(previousValue)) * 100 : 0;
        var trendArrow = change > 0 ? '&#9650;' : (change < 0 ? '&#9660;' : '&#9654;');
        var trendColor = change > 0 ? colorPalette.success : (change < 0 ? colorPalette.danger : colorPalette.gray);

        var formattedValue = formatValue(currentValue, data.metric);
        var targetInfo = '';
        if (data.showTarget && data.targetValue !== null && data.targetValue !== undefined) {
            targetInfo = '<div style="font-size:12px;color:' + colorPalette.gray + ';margin-top:4px;">Target: ' + formatValue(data.targetValue, data.metric) + '</div>';
        }

        var container = document.getElementById(containerId);
        if (!container) return null;

        // Build widget HTML + sparkline
        container.innerHTML =
            '<div style="display:flex;align-items:center;padding:15px 20px;min-height:120px;">' +
                '<div style="flex:1;">' +
                    '<div style="font-size:32px;font-weight:700;color:' + colorPalette.darkGray + ';">' + formattedValue + '</div>' +
                    '<div style="font-size:14px;margin-top:4px;">' +
                        '<span style="color:' + trendColor + ';font-weight:600;">' + trendArrow + ' ' + Math.abs(change).toFixed(1) + '%</span>' +
                        '<span style="color:' + colorPalette.gray + ';margin-left:8px;">vs previous</span>' +
                    '</div>' +
                    targetInfo +
                    '<div style="font-size:13px;color:' + colorPalette.gray + ';margin-top:2px;">' + (data.kpiName || '') + '</div>' +
                '</div>' +
                '<div id="' + containerId + '-spark" style="flex:1;min-width:120px;height:60px;"></div>' +
            '</div>';

        // Render sparkline
        if (sparkData.length > 1) {
            return Highcharts.chart(containerId + '-spark', {
                chart: { type: 'area', backgroundColor: 'transparent', margin: [2, 0, 2, 0], height: 60 },
                title: { text: null },
                credits: { enabled: false },
                exporting: { enabled: false },
                xAxis: { visible: false },
                yAxis: { visible: false },
                legend: { enabled: false },
                tooltip: { enabled: false },
                plotOptions: {
                    area: {
                        fillColor: { linearGradient: { x1: 0, y1: 0, x2: 0, y2: 1 }, stops: [[0, Highcharts.color(colorPalette.primary).setOpacity(0.3).get('rgba')], [1, Highcharts.color(colorPalette.primary).setOpacity(0).get('rgba')]] },
                        marker: { enabled: false },
                        lineWidth: 2,
                        lineColor: colorPalette.primary,
                        states: { hover: { lineWidth: 2 } }
                    }
                },
                series: [{ data: sparkData }]
            });
        }
        return null;
    }

    /**
     * Create Multiple Series Chart
     * Multiple KPIs as separate line series on same chart
     * @param {string} containerId - Container element ID
     * @param {object} data - Chart data
     * @param {object} customOptions - Custom options
     * @returns {Highcharts.Chart} Chart instance
     */
    function createMultipleSeriesChart(containerId, data, customOptions) {
        customOptions = customOptions || {};

        var multiColors = [colorPalette.primary, colorPalette.secondary, colorPalette.success, colorPalette.warning, colorPalette.danger, colorPalette.info];
        var series = sanitizeSeries(data.series || []);

        // Assign colors to each series
        for (var i = 0; i < series.length; i++) {
            if (!series[i].color) {
                series[i].color = multiColors[i % multiColors.length];
            }
            series[i].type = 'line';
        }

        var config = mergeConfig(baseConfig, {
            chart: { type: 'line', zoomType: 'x' },
            title: { text: data.kpiName || 'Multiple KPIs' },
            subtitle: { text: data.description || '' },
            xAxis: {
                categories: data.categories || [],
                crosshair: true,
                labels: { style: { fontSize: '12px' } }
            },
            yAxis: {
                title: { text: data.metric || 'Value' },
                labels: {
                    formatter: function () { return formatValue(this.value, data.metric); }
                },
                plotLines: buildPlotLines({
                    showTarget: data.showTarget,
                    targetValue: data.targetValue,
                    showAverage: data.showAverage,
                    averageValue: data.averageValue,
                    metric: data.metric
                })
            },
            tooltip: {
                shared: true,
                formatter: buildTooltipFormatter(data.metric, 'line')
            },
            plotOptions: {
                line: {
                    marker: { enabled: true, radius: 4 },
                    lineWidth: 2
                }
            },
            legend: { enabled: true },
            series: series
        });

        config = mergeConfig(config, customOptions);
        return Highcharts.chart(containerId, config);
    }

    /**
     * Create Stacked Column Chart
     * Stacked column chart showing parts of a whole
     * @param {string} containerId - Container element ID
     * @param {object} data - Chart data
     * @param {object} customOptions - Custom options
     * @returns {Highcharts.Chart} Chart instance
     */
    function createStackedColumnChart(containerId, data, customOptions) {
        customOptions = customOptions || {};

        var multiColors = [colorPalette.primary, colorPalette.secondary, colorPalette.success, colorPalette.warning, colorPalette.danger, colorPalette.info];
        var series = sanitizeSeries(data.series || []);

        // Assign colors and force column type
        for (var i = 0; i < series.length; i++) {
            if (!series[i].color) {
                series[i].color = multiColors[i % multiColors.length];
            }
            series[i].type = 'column';
        }

        var config = mergeConfig(baseConfig, {
            chart: { type: 'column' },
            title: { text: data.kpiName || 'Stacked KPI Chart' },
            subtitle: { text: data.description || '' },
            xAxis: {
                categories: data.categories || [],
                crosshair: true
            },
            yAxis: {
                min: 0,
                title: { text: data.metric || 'Total' },
                stackLabels: {
                    enabled: true,
                    style: { fontWeight: 'bold', color: colorPalette.darkGray }
                },
                labels: {
                    formatter: function () { return formatValue(this.value, data.metric); }
                }
            },
            tooltip: {
                headerFormat: '<b>{point.x}</b><br/>',
                pointFormat: '{series.name}: {point.y}<br/>Total: {point.stackTotal}'
            },
            plotOptions: {
                column: {
                    stacking: 'normal',
                    borderRadius: 3,
                    dataLabels: {
                        enabled: data.showDataLabels || false
                    }
                }
            },
            legend: { enabled: true },
            series: series
        });

        config = mergeConfig(config, customOptions);
        return Highcharts.chart(containerId, config);
    }

    /**
     * Create Trend Chart
     * Line chart emphasizing target comparison with colored zones
     * @param {string} containerId - Container element ID
     * @param {object} data - Chart data
     * @param {object} customOptions - Custom options
     * @returns {Highcharts.Chart} Chart instance
     */
    function createTrendChart(containerId, data, customOptions) {
        customOptions = customOptions || {};

        var series = sanitizeSeries(data.series || []);
        var targetValue = data.targetValue;

        // Separate actual and target series
        var actualSeries = [];
        var targetSeries = [];
        for (var i = 0; i < series.length; i++) {
            if (series[i].name && series[i].name.toLowerCase() === 'target') {
                targetSeries.push(series[i]);
            } else {
                actualSeries.push(series[i]);
            }
        }

        // If no explicit target series but targetValue exists, create one
        if (targetSeries.length === 0 && targetValue !== null && targetValue !== undefined && data.categories) {
            var tData = [];
            for (var j = 0; j < data.categories.length; j++) {
                tData.push(targetValue);
            }
            targetSeries.push({
                name: 'Target',
                data: tData,
                color: colorPalette.success,
                dashStyle: 'ShortDash',
                lineWidth: 2,
                marker: { enabled: false }
            });
        }

        // Color actual data points based on target
        for (var k = 0; k < actualSeries.length; k++) {
            var s = actualSeries[k];
            s.type = 'line';
            s.color = colorPalette.primary;
            s.lineWidth = 3;
            s.marker = { enabled: true, radius: 5 };

            if (targetValue !== null && targetValue !== undefined && s.data) {
                s.zones = [
                    { value: targetValue, color: colorPalette.danger },
                    { color: colorPalette.success }
                ];
                s.zoneAxis = 'y';
            }
        }

        // Merge all series
        var allSeries = actualSeries.concat(targetSeries);

        var yAxisConfig = {
            title: { text: data.metric || 'Value' },
            labels: {
                formatter: function () { return formatValue(this.value, data.metric); }
            },
            plotLines: [],
            plotBands: []
        };

        // Target plot line
        if (targetValue !== null && targetValue !== undefined) {
            yAxisConfig.plotLines.push({
                value: targetValue,
                color: colorPalette.success,
                width: 2,
                dashStyle: 'ShortDash',
                label: {
                    text: 'Target: ' + formatValue(targetValue, data.metric),
                    align: 'right',
                    style: { color: colorPalette.success, fontWeight: '600' }
                },
                zIndex: 5
            });
        }

        var config = mergeConfig(baseConfig, {
            chart: { type: 'line', zoomType: 'x' },
            title: { text: data.kpiName || 'KPI Trend' },
            subtitle: { text: data.description || '' },
            xAxis: {
                categories: data.categories || [],
                crosshair: true
            },
            yAxis: yAxisConfig,
            tooltip: {
                shared: true,
                formatter: buildTooltipFormatter(data.metric, 'line')
            },
            series: allSeries
        });

        config = mergeConfig(config, customOptions);
        return Highcharts.chart(containerId, config);
    }

    /**
     * Create RAG Column Chart
     * Columns colored Red/Amber/Green based on RAG thresholds
     * @param {string} containerId - Container element ID
     * @param {object} data - Chart data with rag01-rag04 thresholds and direction
     * @param {object} customOptions - Custom options
     * @returns {Highcharts.Chart} Chart instance
     */
    function createRAGColumnChart(containerId, data, customOptions) {
        customOptions = customOptions || {};

        var series = sanitizeSeries(data.series || []);
        var rag01 = data.rag01;
        var rag02 = data.rag02;
        var rag03 = data.rag03;
        var rag04 = data.rag04;
        var direction = data.direction || 1; // 1 = higher is better, 2 = lower is better

        // Color each data point based on RAG thresholds
        for (var i = 0; i < series.length; i++) {
            var s = series[i];
            if (s.name && s.name.toLowerCase() === 'target') continue;

            if (rag01 !== null && rag01 !== undefined && s.data) {
                s.colorByPoint = true;
                var colors = [];
                for (var j = 0; j < s.data.length; j++) {
                    var val = typeof s.data[j] === 'number' ? s.data[j] : parseFloat(s.data[j]) || 0;
                    colors.push(getRAGColor(val, rag01, rag02, rag03, rag04, direction));
                }
                // Convert data to point objects with individual colors
                var pointData = [];
                for (var k = 0; k < s.data.length; k++) {
                    pointData.push({ y: typeof s.data[k] === 'number' ? s.data[k] : parseFloat(s.data[k]) || 0, color: colors[k] });
                }
                s.data = pointData;
            }
            s.type = 'column';
        }

        var config = mergeConfig(baseConfig, {
            chart: { type: 'column' },
            title: { text: data.kpiName || 'RAG Column Chart' },
            subtitle: { text: data.description || '' },
            xAxis: {
                categories: data.categories || [],
                crosshair: true
            },
            yAxis: {
                title: { text: data.metric || 'Value' },
                plotLines: buildPlotLines({
                    showTarget: data.showTarget,
                    targetValue: data.targetValue,
                    metric: data.metric
                }),
                labels: {
                    formatter: function () { return formatValue(this.value, data.metric); }
                }
            },
            tooltip: {
                formatter: buildTooltipFormatter(data.metric, 'column')
            },
            plotOptions: {
                column: {
                    borderRadius: 4,
                    dataLabels: { enabled: data.showDataLabels || false }
                }
            },
            legend: { enabled: series.length > 1 },
            series: series
        });

        config = mergeConfig(config, customOptions);
        return Highcharts.chart(containerId, config);
    }

    /**
     * Create RAG Gauge Chart
     * Gauge with zones colored from KPI RAG thresholds
     * @param {string} containerId - Container element ID
     * @param {object} data - Chart data with rag01-rag04 thresholds and direction
     * @param {object} customOptions - Custom options
     * @returns {Highcharts.Chart} Chart instance
     */
    function createRAGGaugeChart(containerId, data, customOptions) {
        customOptions = customOptions || {};

        var currentValue = data.currentValue || 0;
        if (!currentValue && data.series && data.series.length > 0 && data.series[0].data && data.series[0].data.length > 0) {
            var lastPoint = data.series[0].data[data.series[0].data.length - 1];
            currentValue = Array.isArray(lastPoint) ? lastPoint[1] : (typeof lastPoint === 'number' ? lastPoint : parseFloat(lastPoint) || 0);
        }

        var rag01 = data.rag01 || 0;
        var rag02 = data.rag02 || 33;
        var rag03 = data.rag03 || 66;
        var rag04 = data.rag04 || 100;
        var direction = data.direction || 1; // 1 = higher better, 2 = lower better
        var maxValue = Math.max(rag04, currentValue * 1.2, data.targetValue || 0) || 100;

        // Build plot bands based on direction
        var plotBands = [];
        if (direction === 1) {
            // Higher is better: Red → Amber → Green
            plotBands = [
                { from: rag01, to: rag02, color: colorPalette.danger },
                { from: rag02, to: rag03, color: colorPalette.warning },
                { from: rag03, to: maxValue, color: colorPalette.success }
            ];
        } else {
            // Lower is better: Green → Amber → Red
            plotBands = [
                { from: rag01, to: rag02, color: colorPalette.success },
                { from: rag02, to: rag03, color: colorPalette.warning },
                { from: rag03, to: maxValue, color: colorPalette.danger }
            ];
        }

        var config = mergeConfig(baseConfig, {
            chart: {
                type: 'gauge',
                plotBackgroundColor: null,
                plotBackgroundImage: null,
                plotBorderWidth: 0,
                plotShadow: false,
                height: customOptions.height || '80%'
            },
            title: { text: data.kpiName || 'RAG Gauge' },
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
                min: rag01,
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
                    formatter: function () { return formatValue(this.value, data.metric); }
                },
                title: { text: data.metric || 'Value', y: 20 },
                plotBands: plotBands
            },
            series: [{
                name: 'Value',
                data: [currentValue],
                tooltip: { valueSuffix: ' ' + (data.metric || '') },
                dataLabels: {
                    format: '<div style="text-align:center"><span style="font-size:25px">{y}</span><br/><span style="font-size:12px;opacity:0.4">' + (data.metric || '') + '</span></div>'
                },
                dial: {
                    radius: '80%',
                    backgroundColor: colorPalette.primary,
                    baseWidth: 12,
                    baseLength: '0%',
                    rearLength: '0%'
                },
                pivot: { backgroundColor: colorPalette.primary, radius: 6 }
            }]
        });

        config = mergeConfig(config, customOptions);
        return Highcharts.chart(containerId, config);
    }

    /**
     * Get RAG color for a value based on thresholds and direction
     * @param {number} value - The value to evaluate
     * @param {number} rag01 - Lower threshold
     * @param {number} rag02 - Mid-lower threshold
     * @param {number} rag03 - Mid-upper threshold
     * @param {number} rag04 - Upper threshold
     * @param {number} direction - 1=higher better, 2=lower better
     * @returns {string} Color hex code
     */
    function getRAGColor(value, rag01, rag02, rag03, rag04, direction) {
        if (direction === 1) {
            // Higher is better
            if (value >= rag03) return colorPalette.success;
            if (value >= rag02) return colorPalette.warning;
            return colorPalette.danger;
        } else {
            // Lower is better
            if (value <= rag02) return colorPalette.success;
            if (value <= rag03) return colorPalette.warning;
            return colorPalette.danger;
        }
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
        createSingleKPIWidget: createSingleKPIWidget,
        createMultipleSeriesChart: createMultipleSeriesChart,
        createStackedColumnChart: createStackedColumnChart,
        createTrendChart: createTrendChart,
        createRAGColumnChart: createRAGColumnChart,
        createRAGGaugeChart: createRAGGaugeChart,

        // Utility methods
        formatValue: formatValue,
        getRAGColor: getRAGColor,
        colorPalette: colorPalette,

        // Configuration
        baseConfig: baseConfig
    };

})();
