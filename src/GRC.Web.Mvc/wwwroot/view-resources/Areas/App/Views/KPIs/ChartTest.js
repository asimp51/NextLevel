/**
 * ChartTest.js
 * Interactive KPI chart testing page with drill-down, comparison, and toggles
 * Wires together KPIChartService.js and GetKPIChartDataV2 backend
 */
var ChartTest = (function () {
    'use strict';

    var _kpIsService = abp.services.app.kPIs;

    // ========================================
    // STATE
    // ========================================
    var currentChart = null;
    var currentKPIId = null;
    var currentChartType = 'line';
    var currentData = null;
    var sampleCharts = []; // Track sample chart instances for cleanup

    var drilldownState = {
        history: [],      // [{level, context, label}]
        currentLevel: 'Year',
        currentContext: null
    };

    var levelMap = {
        'Year': { next: 'Quarter', label: 'Year' },
        'Quarter': { next: 'Month', label: 'Quarter' },
        'Month': { next: 'Week', label: 'Month' },
        'Week': { next: 'Day', label: 'Week' },
        'Day': { next: null, label: 'Day' }
    };

    // ========================================
    // INITIALIZATION
    // ========================================
    function init() {
        // Initialize flatpickr date pickers
        flatpickr('#ChartTestStartDate', {
            dateFormat: 'Y-m-d',
            onChange: function () {
                if (currentKPIId) {
                    resetDrilldown();
                    loadChart();
                }
            }
        });
        flatpickr('#ChartTestEndDate', {
            dateFormat: 'Y-m-d',
            onChange: function () {
                if (currentKPIId) {
                    resetDrilldown();
                    loadChart();
                }
            }
        });

        bindEvents();

        // SignalR: Auto-refresh chart when KPI data is updated
        abp.event.on('app.kpi.updated', function (kpiId, data) {
            if (kpiId === currentKPIId) {
                loadChart();
            }
        });
    }

    function bindEvents() {
        // KPI selector
        $('#ChartTestKPISelector').off('change').on('change', function () {
            var kpiId = $(this).val();
            if (kpiId) {
                currentKPIId = parseInt(kpiId);
                resetDrilldown();
                loadChart();
            } else {
                currentKPIId = null;
                destroyChart();
                showEmptyState();
            }
        });

        // Chart type buttons
        $('.btn-chart-type').off('click').on('click', function () {
            $('.btn-chart-type').removeClass('active');
            $(this).addClass('active');
            currentChartType = $(this).data('chart-type');
            update3DVisibility();
            if (currentKPIId) {
                loadChart();
            }
        });

        // Date preset buttons
        $('.date-preset').off('click').on('click', function () {
            $('.date-preset').removeClass('active');
            $(this).addClass('active');
            var months = parseInt($(this).data('months'));
            var endDate = new Date();
            var startDate = new Date();
            startDate.setMonth(startDate.getMonth() - months);
            // Use flatpickr setDate to update
            var startPicker = document.getElementById('ChartTestStartDate')._flatpickr;
            var endPicker = document.getElementById('ChartTestEndDate')._flatpickr;
            if (startPicker) startPicker.setDate(startDate, false);
            if (endPicker) endPicker.setDate(endDate, false);
            if (currentKPIId) {
                resetDrilldown();
                loadChart();
            }
        });

        // Date pickers handled by flatpickr onChange in init()

        // Frequency selector
        $('#ChartTestFrequency').off('change').on('change', function () {
            if (currentKPIId) {
                resetDrilldown();
                loadChart();
            }
        });

        // Compare KPI selector
        $('#ChartTestCompareKPI').off('change').on('change', function () {
            if (currentKPIId) {
                loadChart();
            }
        });

        // Toggle switches
        $('#ChartTestShowTarget, #ChartTestShowAverage, #ChartTestShowCumulative, #ChartTestShowDataLabels, #ChartTestDarkMode, #ChartTestEnable3D')
            .off('change').on('change', function () {
                if (currentKPIId) {
                    loadChart();
                }
            });

        // Initial 3D visibility
        update3DVisibility();

        // Show All Charts button
        $('#btnShowAllCharts').off('click').on('click', function () {
            showAllSampleCharts();
        });
    }

    /**
     * Show/hide 3D toggle based on chart type capability
     */
    function update3DVisibility() {
        var _3dTypes = ['column', 'bar'];
        if (_3dTypes.indexOf(currentChartType) >= 0) {
            $('#ChartTest3DSection').show();
        } else {
            $('#ChartTest3DSection').hide();
            $('#ChartTestEnable3D').prop('checked', false);
        }
    }

    // ========================================
    // CHART LOADING
    // ========================================
    function loadChart() {
        if (!currentKPIId) return;

        var input = buildInput();

        hideEmptyState();
        abp.ui.setBusy($('#ChartTestContainer'));

        _kpIsService.getKPIChartDataV2(input)
            .done(function (data) {
                abp.ui.clearBusy($('#ChartTestContainer'));
                currentData = data;

                // Apply toggle overrides to data object
                data.showTarget = $('#ChartTestShowTarget').is(':checked');
                data.showAverage = $('#ChartTestShowAverage').is(':checked');
                data.showDataLabels = $('#ChartTestShowDataLabels').is(':checked');

                renderChart(data);
            })
            .fail(function (error) {
                abp.ui.clearBusy($('#ChartTestContainer'));
                abp.notify.error('Failed to load chart data.');
                console.error('GetKPIChartDataV2 error:', error);
            });
    }

    function buildInput() {
        var input = {
            kPIId: currentKPIId,
            chartType: currentChartType,
            startDate: $('#ChartTestStartDate').val() || null,
            endDate: $('#ChartTestEndDate').val() || null,
            frequency: $('#ChartTestFrequency').val(),
            showTarget: $('#ChartTestShowTarget').is(':checked'),
            showAverage: $('#ChartTestShowAverage').is(':checked'),
            showCumulative: $('#ChartTestShowCumulative').is(':checked'),
            showDataLabels: $('#ChartTestShowDataLabels').is(':checked'),
            drilldownLevel: drilldownState.currentLevel,
            drilldownContext: drilldownState.currentContext
        };

        var compareId = $('#ChartTestCompareKPI').val();
        if (compareId) {
            input.compareKPIId = parseInt(compareId);
        }

        return input;
    }

    // ========================================
    // CHART RENDERING
    // ========================================
    function renderChart(data) {
        destroyChart();

        var containerId = 'ChartTestContainer';
        var customOptions = {};

        // Add drill-down handler if enabled
        if (data.enableDrilldown && levelMap[drilldownState.currentLevel] && levelMap[drilldownState.currentLevel].next) {
            customOptions.onDrilldown = function (drilldownId, callback) {
                handleDrilldown(drilldownId);
            };
        }

        // Add click handler for data points (for drill-down)
        customOptions.plotOptions = {
            series: {
                cursor: (data.enableDrilldown && levelMap[drilldownState.currentLevel] && levelMap[drilldownState.currentLevel].next) ? 'pointer' : 'default',
                point: {
                    events: {
                        click: function () {
                            if (data.enableDrilldown && levelMap[drilldownState.currentLevel] && levelMap[drilldownState.currentLevel].next) {
                                handleDrilldown(this.drilldown || this.category);
                            }
                        }
                    }
                }
            }
        };

        // Dark mode theme
        if ($('#ChartTestDarkMode').is(':checked')) {
            customOptions.chart = $.extend(true, {}, customOptions.chart || {}, {
                backgroundColor: '#2b2b2b',
                style: { color: '#e0e0e0' }
            });
            customOptions.title = { style: { color: '#e0e0e0' } };
            customOptions.subtitle = { style: { color: '#aaa' } };
            customOptions.xAxis = {
                labels: { style: { color: '#ccc' } },
                gridLineColor: '#444', lineColor: '#555', tickColor: '#555'
            };
            customOptions.yAxis = {
                labels: { style: { color: '#ccc' } },
                gridLineColor: '#444',
                title: { style: { color: '#ccc' } }
            };
            customOptions.legend = { itemStyle: { color: '#ccc' }, itemHoverStyle: { color: '#fff' } };
            customOptions.tooltip = { backgroundColor: '#333', style: { color: '#e0e0e0' }, borderColor: '#555' };
        }

        // 3D effect - only for column and bar
        var _3dTypes = ['column', 'bar'];
        if ($('#ChartTestEnable3D').is(':checked') && _3dTypes.indexOf(currentChartType) >= 0) {
            customOptions.chart = $.extend(true, {}, customOptions.chart || {}, {
                options3d: { enabled: true, alpha: 15, beta: 15, depth: 50, viewDistance: 25 }
            });
            customOptions.plotOptions = $.extend(true, {}, customOptions.plotOptions || {}, {
                column: { depth: 25 }
            });
        }

        try {
            switch (currentChartType) {
                case 'line':
                    currentChart = KPIChartService.createLineChart(containerId, data, customOptions);
                    break;
                case 'column':
                    currentChart = KPIChartService.createColumnChart(containerId, data, customOptions);
                    break;
                case 'area':
                    currentChart = KPIChartService.createAreaChart(containerId, data, customOptions);
                    break;
                case 'bar':
                    // Bar is a column chart with inverted axes
                    customOptions.chart = $.extend(true, {}, customOptions.chart || {}, { inverted: true });
                    currentChart = KPIChartService.createColumnChart(containerId, data, customOptions);
                    break;
                case 'gauge':
                    currentChart = KPIChartService.createGaugeChart(containerId, data, customOptions);
                    break;
                default:
                    currentChart = KPIChartService.createLineChart(containerId, data, customOptions);
                    break;
            }
        } catch (ex) {
            console.error('Chart render error:', ex);
            abp.notify.error('Failed to render chart.');
        }
    }

    // ========================================
    // DRILL-DOWN
    // ========================================
    function handleDrilldown(drilldownId) {
        var currentLevelInfo = levelMap[drilldownState.currentLevel];
        if (!currentLevelInfo || !currentLevelInfo.next) {
            return; // Already at deepest level
        }

        // Parse drilldown context from the drilldownId
        var drilldownContext = parseDrilldownContext(drilldownId);

        // Push current state to history
        drilldownState.history.push({
            level: drilldownState.currentLevel,
            context: drilldownState.currentContext,
            label: drilldownId
        });

        // Advance to next level
        drilldownState.currentLevel = currentLevelInfo.next;
        drilldownState.currentContext = drilldownContext;

        // Update UI
        updateBreadcrumb();
        loadChart();
    }

    function parseDrilldownContext(drilldownId) {
        // drilldownId could be a date string or label like "2024", "Q1 2024", "Jan 2024"
        // Try to parse as a date context for the backend
        if (!drilldownId) return null;

        var id = drilldownId.toString();

        // Year: "2024" -> "2024-01-01"
        if (/^\d{4}$/.test(id)) {
            return id + '-01-01';
        }

        // Quarter: "Q1 2024" -> "2024-01-01", "Q2 2024" -> "2024-04-01"
        var qMatch = id.match(/Q(\d)\s*(\d{4})/);
        if (qMatch) {
            var quarter = parseInt(qMatch[1]);
            var year = qMatch[2];
            var month = ((quarter - 1) * 3 + 1).toString().padStart(2, '0');
            return year + '-' + month + '-01';
        }

        // Month: "Jan 2024", "Feb 2024" etc.
        var months = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'];
        for (var i = 0; i < months.length; i++) {
            if (id.indexOf(months[i]) >= 0) {
                var mMatch = id.match(/(\w+)\s*(\d{4})/);
                if (mMatch) {
                    return mMatch[2] + '-' + (i + 1).toString().padStart(2, '0') + '-01';
                }
            }
        }

        // Week: "Week X" or similar - use as-is (backend handles it)
        // Fallback: try ISO date parse
        var d = new Date(id);
        if (!isNaN(d.getTime())) {
            return formatDate(d);
        }

        return id;
    }

    function onBreadcrumbClick(index) {
        if (index < 0) {
            // Reset to root
            resetDrilldown();
            loadChart();
            return;
        }

        // Slice history to that index
        var target = drilldownState.history[index];
        drilldownState.history = drilldownState.history.slice(0, index);
        drilldownState.currentLevel = target.level;
        drilldownState.currentContext = target.context;

        updateBreadcrumb();
        loadChart();
    }

    function resetDrilldown() {
        drilldownState.history = [];
        drilldownState.currentLevel = 'Year';
        drilldownState.currentContext = null;
        $('#DrilldownBreadcrumb').hide();
    }

    function updateBreadcrumb() {
        var $list = $('#DrilldownBreadcrumbList');
        $list.empty();

        if (drilldownState.history.length === 0) {
            $('#DrilldownBreadcrumb').hide();
            return;
        }

        $('#DrilldownBreadcrumb').show();

        // Root item
        $list.append('<li class="breadcrumb-item"><a href="#" class="breadcrumb-link" data-index="-1">All</a></li>');

        // History items
        for (var i = 0; i < drilldownState.history.length; i++) {
            var item = drilldownState.history[i];
            $list.append('<li class="breadcrumb-item"><a href="#" class="breadcrumb-link" data-index="' + i + '">' + escapeHtml(item.label) + '</a></li>');
        }

        // Current level (active, no link)
        $list.append('<li class="breadcrumb-item active">' + drilldownState.currentLevel + '</li>');

        // Bind click events
        $list.find('.breadcrumb-link').off('click').on('click', function (e) {
            e.preventDefault();
            var idx = parseInt($(this).data('index'));
            onBreadcrumbClick(idx);
        });
    }

    // ========================================
    // HELPERS
    // ========================================
    function destroyChart() {
        if (currentChart) {
            try {
                currentChart.destroy();
            } catch (e) { }
            currentChart = null;
        }
    }

    function showEmptyState() {
        $('#ChartEmptyState').show();
    }

    function hideEmptyState() {
        $('#ChartEmptyState').hide();
    }

    function formatDate(d) {
        var month = (d.getMonth() + 1).toString().padStart(2, '0');
        var day = d.getDate().toString().padStart(2, '0');
        return d.getFullYear() + '-' + month + '-' + day;
    }

    function escapeHtml(text) {
        var div = document.createElement('div');
        div.appendChild(document.createTextNode(text));
        return div.innerHTML;
    }

    // ========================================
    // SHOW ALL SAMPLE CHARTS
    // ========================================
    function showAllSampleCharts() {
        // Destroy any previously rendered sample charts
        for (var i = 0; i < sampleCharts.length; i++) {
            try { sampleCharts[i].destroy(); } catch (e) { }
        }
        sampleCharts = [];

        var cats = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun'];
        var colors = ['#2196F3', '#4CAF50', '#FF9800', '#F44336', '#9C27B0', '#00BCD4', '#795548'];

        // Helper to push chart
        function s(chart) { if (chart) sampleCharts.push(chart); }

        // ---- 1. Line ----
        s(Highcharts.chart('sample-line', {
            chart: { type: 'line' }, title: { text: 'Line Chart' },
            xAxis: { categories: cats }, credits: { enabled: false },
            series: [{ name: 'Revenue', data: [12, 19, 15, 25, 22, 30], color: colors[0] }]
        }));

        // ---- 2. Spline ----
        s(Highcharts.chart('sample-spline', {
            chart: { type: 'spline' }, title: { text: 'Spline Chart' },
            xAxis: { categories: cats }, credits: { enabled: false },
            series: [{ name: 'Temperature', data: [22, 24, 19, 27, 30, 28], color: colors[1] }]
        }));

        // ---- 3. Column ----
        s(Highcharts.chart('sample-column', {
            chart: { type: 'column' }, title: { text: 'Column Chart' },
            xAxis: { categories: cats }, credits: { enabled: false },
            series: [{ name: 'Sales', data: [45, 62, 38, 71, 55, 80], color: colors[0] }]
        }));

        // ---- 4. Bar (Horizontal) ----
        s(Highcharts.chart('sample-bar', {
            chart: { type: 'bar' }, title: { text: 'Bar Chart (Horizontal)' },
            xAxis: { categories: ['HR', 'Finance', 'IT', 'Operations', 'Marketing'] },
            credits: { enabled: false },
            series: [{ name: 'Headcount', data: [25, 18, 42, 35, 20], color: colors[2] }]
        }));

        // ---- 5. Area ----
        s(Highcharts.chart('sample-area', {
            chart: { type: 'area' }, title: { text: 'Area Chart' },
            xAxis: { categories: cats }, credits: { enabled: false },
            plotOptions: { area: { fillOpacity: 0.3 } },
            series: [{ name: 'Visitors', data: [500, 620, 580, 740, 810, 900], color: colors[0] }]
        }));

        // ---- 6. Area Spline ----
        s(Highcharts.chart('sample-areaspline', {
            chart: { type: 'areaspline' }, title: { text: 'Area Spline' },
            xAxis: { categories: cats }, credits: { enabled: false },
            plotOptions: { areaspline: { fillOpacity: 0.25 } },
            series: [
                { name: 'Actual', data: [30, 45, 35, 55, 48, 60], color: colors[0] },
                { name: 'Target', data: [25, 40, 40, 50, 50, 55], color: colors[3] }
            ]
        }));

        // ---- 7. Scatter ----
        s(Highcharts.chart('sample-scatter', {
            chart: { type: 'scatter', zoomType: 'xy' }, title: { text: 'Scatter Plot' },
            credits: { enabled: false },
            xAxis: { title: { text: 'Height (cm)' } },
            yAxis: { title: { text: 'Weight (kg)' } },
            series: [{
                name: 'Employees',
                color: colors[4],
                data: [[160,55],[165,62],[170,68],[175,72],[180,80],[155,50],[168,65],[172,70],[178,76],[182,85]]
            }]
        }));

        // ---- 8. Pie ----
        s(Highcharts.chart('sample-pie', {
            chart: { type: 'pie' }, title: { text: 'Pie Chart' },
            credits: { enabled: false },
            plotOptions: { pie: { dataLabels: { enabled: true, format: '{point.name}: {point.percentage:.1f}%' } } },
            series: [{ name: 'Share',
                data: [
                    { name: 'Safety', y: 35, color: colors[0] },
                    { name: 'Quality', y: 25, color: colors[1] },
                    { name: 'Environment', y: 20, color: colors[2] },
                    { name: 'Compliance', y: 15, color: colors[3] },
                    { name: 'Other', y: 5, color: colors[4] }
                ]
            }]
        }));

        // ---- 9. Donut ----
        s(Highcharts.chart('sample-donut', {
            chart: { type: 'pie' }, title: { text: 'Donut Chart' },
            credits: { enabled: false },
            plotOptions: { pie: { innerSize: '60%', dataLabels: { enabled: true, format: '{point.name}: {point.y}' } } },
            series: [{ name: 'Status',
                data: [
                    { name: 'Open', y: 12, color: '#F44336' },
                    { name: 'In Progress', y: 8, color: '#FF9800' },
                    { name: 'Closed', y: 25, color: '#4CAF50' },
                    { name: 'Overdue', y: 5, color: '#9C27B0' }
                ]
            }]
        }));

        // ---- 10. Stacked Column ----
        s(Highcharts.chart('sample-stacked', {
            chart: { type: 'column' }, title: { text: 'Stacked Column' },
            xAxis: { categories: cats }, credits: { enabled: false },
            plotOptions: { column: { stacking: 'normal' } },
            series: [
                { name: 'Dept A', data: [10, 15, 12, 18, 14, 20], color: colors[0] },
                { name: 'Dept B', data: [8, 12, 10, 14, 11, 16], color: colors[1] },
                { name: 'Dept C', data: [5, 8, 6, 10, 8, 12], color: colors[2] }
            ]
        }));

        // ---- 11. Angular Gauge ----
        s(Highcharts.chart('sample-gauge', {
            chart: { type: 'gauge' }, title: { text: 'Angular Gauge' },
            credits: { enabled: false },
            pane: { startAngle: -150, endAngle: 150,
                background: [{ backgroundColor: { linearGradient: { x1:0,y1:0,x2:0,y2:1 }, stops: [[0,'#FFF'],[1,'#DDD']] },
                    borderWidth: 0, outerRadius: '109%' },
                    { backgroundColor: { linearGradient: { x1:0,y1:0,x2:0,y2:1 }, stops: [[0,'#DDD'],[1,'#FFF']] },
                    borderWidth: 1, outerRadius: '107%' }, {}, { backgroundColor: '#DDD', borderWidth: 0, outerRadius: '105%', innerRadius: '103%' }]
            },
            yAxis: { min: 0, max: 100,
                plotBands: [
                    { from: 0, to: 40, color: '#DF5353' },
                    { from: 40, to: 70, color: '#DDDF0D' },
                    { from: 70, to: 100, color: '#55BF3B' }
                ]
            },
            series: [{ name: 'KPI', data: [72], tooltip: { valueSuffix: '%' } }]
        }));

        // ---- 12. Solid Gauge ----
        s(Highcharts.chart('sample-solidgauge', {
            chart: { type: 'solidgauge' }, title: { text: 'Solid Gauge' },
            credits: { enabled: false },
            pane: { center: ['50%', '85%'], size: '140%', startAngle: -90, endAngle: 90,
                background: { backgroundColor: '#EEE', innerRadius: '60%', outerRadius: '100%', shape: 'arc' }
            },
            yAxis: { min: 0, max: 100, stops: [[0.1,'#55BF3B'],[0.5,'#DDDF0D'],[0.9,'#DF5353']],
                lineWidth: 0, tickWidth: 0, minorTickInterval: null, tickAmount: 2,
                labels: { y: 16 }
            },
            series: [{ name: 'Progress', data: [68], dataLabels: { format: '<div style="text-align:center"><span style="font-size:20px">{y}%</span></div>' },
                tooltip: { valueSuffix: '%' } }]
        }));

        // ---- 13. Bubble ----
        s(Highcharts.chart('sample-bubble', {
            chart: { type: 'bubble', zoomType: 'xy' }, title: { text: 'Bubble Chart' },
            credits: { enabled: false },
            xAxis: { title: { text: 'Risk Likelihood' } },
            yAxis: { title: { text: 'Risk Impact' } },
            series: [{
                name: 'Risks', color: 'rgba(244,67,54,0.5)',
                data: [[10,20,15],[30,40,25],[50,30,10],[20,60,30],[70,50,20],[40,10,8]]
            }]
        }));

        // ---- 14. Polar / Spider ----
        s(Highcharts.chart('sample-polar', {
            chart: { polar: true, type: 'line' }, title: { text: 'Polar / Spider Chart' },
            credits: { enabled: false },
            pane: { size: '80%' },
            xAxis: { categories: ['Safety', 'Quality', 'Delivery', 'Cost', 'Morale', 'Environment'],
                tickmarkPlacement: 'on', lineWidth: 0 },
            yAxis: { gridLineInterpolation: 'polygon', lineWidth: 0, min: 0, max: 100 },
            series: [
                { name: 'Actual', data: [85, 70, 90, 60, 75, 80], pointPlacement: 'on', color: colors[0] },
                { name: 'Target', data: [90, 80, 85, 70, 80, 85], pointPlacement: 'on', color: colors[3], dashStyle: 'dash' }
            ]
        }));

        // ---- 15. Area Range ----
        s(Highcharts.chart('sample-arearange', {
            chart: { type: 'arearange' }, title: { text: 'Area Range' },
            credits: { enabled: false },
            xAxis: { categories: cats },
            yAxis: { title: { text: 'Temperature (°C)' } },
            series: [{ name: 'Temperature Range', color: colors[5],
                data: [[5,15],[8,18],[10,22],[12,25],[15,28],[18,32]],
                fillOpacity: 0.3
            }]
        }));

        // ---- 16. Column Range ----
        s(Highcharts.chart('sample-columnrange', {
            chart: { type: 'columnrange', inverted: true }, title: { text: 'Column Range' },
            credits: { enabled: false },
            xAxis: { categories: cats },
            yAxis: { title: { text: 'Values' } },
            series: [{ name: 'Range', color: colors[0],
                data: [[-5,10],[-2,15],[0,20],[3,22],[5,25],[8,30]]
            }]
        }));

        // ---- 17. Waterfall ----
        s(Highcharts.chart('sample-waterfall', {
            chart: { type: 'waterfall' }, title: { text: 'Waterfall Chart' },
            credits: { enabled: false },
            xAxis: { type: 'category' },
            yAxis: { title: { text: 'USD ($)' } },
            series: [{ name: 'Profit', upColor: '#4CAF50', color: '#F44336',
                data: [
                    { name: 'Revenue', y: 120000 },
                    { name: 'COGS', y: -45000 },
                    { name: 'Gross Profit', isIntermediateSum: true, color: '#2196F3' },
                    { name: 'Salaries', y: -30000 },
                    { name: 'Marketing', y: -15000 },
                    { name: 'R&D', y: -10000 },
                    { name: 'Net Profit', isSum: true, color: '#2196F3' }
                ],
                dataLabels: { enabled: true, formatter: function () { return Highcharts.numberFormat(this.y / 1000, 0) + 'K'; } }
            }]
        }));

        // ---- 18. Box Plot ----
        s(Highcharts.chart('sample-boxplot', {
            chart: { type: 'boxplot' }, title: { text: 'Box Plot' },
            credits: { enabled: false },
            xAxis: { categories: ['Dept A', 'Dept B', 'Dept C', 'Dept D', 'Dept E'] },
            yAxis: { title: { text: 'Score' } },
            series: [{ name: 'Scores', color: colors[0],
                data: [[20,30,45,60,75],[25,35,50,65,80],[15,25,40,55,70],[30,40,55,70,85],[10,20,35,50,65]]
            }]
        }));

        // ---- 19. Packed Bubble ----
        s(Highcharts.chart('sample-packedbubble', {
            chart: { type: 'packedbubble', height: '300px' }, title: { text: 'Packed Bubble' },
            credits: { enabled: false },
            tooltip: { useHTML: true, pointFormat: '<b>{point.name}:</b> {point.value}' },
            plotOptions: { packedbubble: { minSize: '20%', maxSize: '100%', layoutAlgorithm: { gravitationalConstant: 0.02 },
                dataLabels: { enabled: true, format: '{point.name}', style: { color: 'black', textOutline: 'none', fontWeight: 'normal', fontSize: '9px' } }
            } },
            series: [
                { name: 'Safety', data: [{ name: 'Fire', value: 25 },{ name: 'Slip', value: 18 },{ name: 'Chemical', value: 10 }] },
                { name: 'Quality', data: [{ name: 'Defect', value: 30 },{ name: 'Rework', value: 15 }] },
                { name: 'Env', data: [{ name: 'Spill', value: 12 },{ name: 'Emission', value: 8 }] }
            ]
        }));

        // ---- 20. 3D Column ----
        s(Highcharts.chart('sample-3dcolumn', {
            chart: { type: 'column', options3d: { enabled: true, alpha: 15, beta: 15, depth: 50 } },
            title: { text: '3D Column' }, credits: { enabled: false },
            xAxis: { categories: cats },
            plotOptions: { column: { depth: 25 } },
            series: [{ name: 'Output', data: [40, 55, 48, 65, 58, 72], color: colors[0] }]
        }));

        // ---- 21. 3D Pie ----
        s(Highcharts.chart('sample-3dpie', {
            chart: { type: 'pie', options3d: { enabled: true, alpha: 45, beta: 0 } },
            title: { text: '3D Pie' }, credits: { enabled: false },
            plotOptions: { pie: { depth: 35, dataLabels: { enabled: true, format: '{point.name}: {point.percentage:.0f}%' } } },
            series: [{ name: 'Share', data: [
                { name: 'Chrome', y: 60 },{ name: 'Firefox', y: 15 },{ name: 'Safari', y: 12 },
                { name: 'Edge', y: 8 },{ name: 'Other', y: 5 }
            ] }]
        }));

        // ---- 22. Funnel ----
        s(Highcharts.chart('sample-funnel', {
            chart: { type: 'funnel' }, title: { text: 'Funnel Chart' },
            credits: { enabled: false },
            plotOptions: { series: { dataLabels: { enabled: true, format: '<b>{point.name}</b> ({point.y:,.0f})' },
                neckWidth: '30%', neckHeight: '25%', width: '80%' } },
            series: [{ name: 'Pipeline', data: [
                ['Leads', 1200],['Qualified', 800],['Proposals', 450],['Negotiations', 200],['Closed', 120]
            ] }]
        }));

        // ---- 23. Heatmap ----
        s(Highcharts.chart('sample-heatmap', {
            chart: { type: 'heatmap' }, title: { text: 'Heatmap' },
            credits: { enabled: false },
            xAxis: { categories: ['Mon','Tue','Wed','Thu','Fri'] },
            yAxis: { categories: ['Morning','Afternoon','Evening'], title: null, reversed: true },
            colorAxis: { min: 0, max: 100, minColor: '#FFFFFF', maxColor: '#2196F3' },
            series: [{ name: 'Activity', borderWidth: 1, borderColor: '#ccc',
                data: [[0,0,25],[0,1,50],[0,2,70],[1,0,30],[1,1,60],[1,2,80],
                       [2,0,40],[2,1,75],[2,2,90],[3,0,35],[3,1,55],[3,2,65],
                       [4,0,20],[4,1,45],[4,2,50]],
                dataLabels: { enabled: true, color: '#000' }
            }]
        }));

        // ---- 24. Treemap ----
        s(Highcharts.chart('sample-treemap', {
            chart: { type: 'treemap' }, title: { text: 'Treemap' },
            credits: { enabled: false },
            colorAxis: { minColor: '#E3F2FD', maxColor: '#1565C0' },
            series: [{ type: 'treemap', layoutAlgorithm: 'squarified',
                data: [
                    { name: 'Safety', value: 35, colorValue: 35 },
                    { name: 'Quality', value: 25, colorValue: 25 },
                    { name: 'Environment', value: 20, colorValue: 20 },
                    { name: 'Compliance', value: 15, colorValue: 15 },
                    { name: 'Training', value: 12, colorValue: 12 },
                    { name: 'Audit', value: 10, colorValue: 10 },
                    { name: 'Risk', value: 8, colorValue: 8 },
                    { name: 'Incident', value: 5, colorValue: 5 }
                ]
            }]
        }));

        // ---- 25. Sankey ----
        s(Highcharts.chart('sample-sankey', {
            title: { text: 'Sankey Diagram' }, credits: { enabled: false },
            series: [{ type: 'sankey', name: 'Flow',
                keys: ['from', 'to', 'weight'],
                data: [
                    ['Incidents', 'Investigation', 40],
                    ['Incidents', 'Quick Fix', 20],
                    ['Investigation', 'Root Cause', 30],
                    ['Investigation', 'No Action', 10],
                    ['Root Cause', 'Corrective Action', 25],
                    ['Root Cause', 'Preventive Action', 5],
                    ['Quick Fix', 'Closed', 20],
                    ['Corrective Action', 'Closed', 25],
                    ['Preventive Action', 'Closed', 5],
                    ['No Action', 'Closed', 10]
                ]
            }]
        }));

        // ---- 26. Network Graph ----
        s(Highcharts.chart('sample-networkgraph', {
            chart: { type: 'networkgraph' }, title: { text: 'Network Graph' },
            credits: { enabled: false },
            plotOptions: { networkgraph: { layoutAlgorithm: { enableSimulation: true },
                keys: ['from', 'to'] } },
            series: [{ name: 'Dependencies',
                dataLabels: { enabled: true, linkFormat: '' },
                data: [
                    ['Risk Mgmt', 'Audit'],['Risk Mgmt', 'Compliance'],['Risk Mgmt', 'Incidents'],
                    ['Audit', 'Findings'],['Audit', 'CAR'],['Incidents', 'CAR'],
                    ['Compliance', 'Training'],['CAR', 'Verification'],['Findings', 'CAR']
                ]
            }]
        }));

        // ---- 27. Bullet ----
        s(Highcharts.chart('sample-bullet', {
            chart: { type: 'bullet', inverted: true }, title: { text: 'Bullet Chart' },
            credits: { enabled: false },
            xAxis: { categories: ['Revenue', 'Profit', 'Satisfaction'] },
            yAxis: { title: null,
                plotBands: [
                    { from: 0, to: 50, color: '#F44336' },
                    { from: 50, to: 75, color: '#FF9800' },
                    { from: 75, to: 100, color: '#4CAF50' }
                ]
            },
            plotOptions: { bullet: { targetOptions: { width: '140%' } } },
            series: [{ name: 'KPI',
                data: [{ y: 65, target: 80 },{ y: 72, target: 70 },{ y: 88, target: 85 }]
            }]
        }));

        // ---- 28. Wordcloud ----
        s(Highcharts.chart('sample-wordcloud', {
            chart: { type: 'wordcloud' }, title: { text: 'Wordcloud' },
            credits: { enabled: false },
            series: [{ type: 'wordcloud', name: 'Frequency',
                data: [
                    { name: 'Safety', weight: 50 },{ name: 'Risk', weight: 40 },
                    { name: 'Compliance', weight: 35 },{ name: 'Quality', weight: 30 },
                    { name: 'Audit', weight: 28 },{ name: 'Incident', weight: 25 },
                    { name: 'Training', weight: 22 },{ name: 'Environment', weight: 20 },
                    { name: 'HSE', weight: 18 },{ name: 'Policy', weight: 15 },
                    { name: 'Procedure', weight: 14 },{ name: 'KPI', weight: 12 },
                    { name: 'Objective', weight: 11 },{ name: 'Document', weight: 10 },
                    { name: 'BCM', weight: 9 },{ name: 'MOC', weight: 8 },
                    { name: 'CAPA', weight: 7 },{ name: 'Finding', weight: 6 }
                ]
            }]
        }));

        // ---- 29. Sunburst ----
        s(Highcharts.chart('sample-sunburst', {
            chart: { type: 'sunburst' }, title: { text: 'Sunburst' },
            credits: { enabled: false },
            series: [{ type: 'sunburst', name: 'GRC',
                allowDrillToNode: true,
                data: [
                    { id: '0', parent: '', name: 'GRC' },
                    { id: '1', parent: '0', name: 'Governance', value: 30 },
                    { id: '2', parent: '0', name: 'Risk', value: 40 },
                    { id: '3', parent: '0', name: 'Compliance', value: 30 },
                    { parent: '1', name: 'Policies', value: 15 },
                    { parent: '1', name: 'Objectives', value: 15 },
                    { parent: '2', name: 'Assessment', value: 20 },
                    { parent: '2', name: 'Mitigation', value: 20 },
                    { parent: '3', name: 'Audit', value: 15 },
                    { parent: '3', name: 'Training', value: 15 }
                ],
                dataLabels: { format: '{point.name}', style: { textOutline: false, fontSize: '10px' } }
            }]
        }));

        // ---- 30. Venn ----
        s(Highcharts.chart('sample-venn', {
            chart: { type: 'venn' }, title: { text: 'Venn Diagram' },
            credits: { enabled: false },
            series: [{ type: 'venn', name: 'GRC',
                data: [
                    { sets: ['Safety'], value: 40, name: 'Safety' },
                    { sets: ['Quality'], value: 35, name: 'Quality' },
                    { sets: ['Environment'], value: 30, name: 'Environment' },
                    { sets: ['Safety', 'Quality'], value: 15, name: 'S+Q' },
                    { sets: ['Safety', 'Environment'], value: 10, name: 'S+E' },
                    { sets: ['Quality', 'Environment'], value: 8, name: 'Q+E' },
                    { sets: ['Safety', 'Quality', 'Environment'], value: 5, name: 'All' }
                ]
            }]
        }));

        // ---- 31. Timeline ----
        s(Highcharts.chart('sample-timeline', {
            chart: { type: 'timeline' }, title: { text: 'Timeline' },
            credits: { enabled: false },
            xAxis: { visible: false }, yAxis: { visible: false },
            series: [{ data: [
                { name: 'Risk Assessment', label: 'Jan 2025', description: 'Annual risk review completed' },
                { name: 'Internal Audit', label: 'Mar 2025', description: 'ISO 9001 audit conducted' },
                { name: 'Management Review', label: 'Jun 2025', description: 'Semi-annual review' },
                { name: 'Certification', label: 'Sep 2025', description: 'External certification audit' },
                { name: 'Continuous Improvement', label: 'Dec 2025', description: 'Year-end assessment' }
            ] }]
        }));

        // ---- 32. Dependency Wheel ----
        s(Highcharts.chart('sample-depwheel', {
            title: { text: 'Dependency Wheel' }, credits: { enabled: false },
            series: [{ type: 'dependencywheel', name: 'Connections',
                keys: ['from', 'to', 'weight'],
                data: [
                    ['Risk', 'Audit', 5],['Risk', 'Incident', 4],['Risk', 'KPI', 3],
                    ['Audit', 'CAPA', 6],['Audit', 'Compliance', 4],
                    ['Incident', 'CAPA', 5],['Incident', 'Investigation', 3],
                    ['CAPA', 'Verification', 4],['Compliance', 'Training', 3],
                    ['KPI', 'Objective', 2]
                ],
                dataLabels: { style: { fontSize: '10px' } }
            }]
        }));

        // ---- 33. Streamgraph ----
        s(Highcharts.chart('sample-streamgraph', {
            chart: { type: 'streamgraph' }, title: { text: 'Streamgraph' },
            credits: { enabled: false },
            xAxis: { categories: ['Q1','Q2','Q3','Q4','Q1','Q2','Q3','Q4'] },
            series: [
                { name: 'Incidents', data: [10,15,12,8,11,14,9,7], color: colors[3] },
                { name: 'Audits', data: [5,8,6,4,6,9,5,3], color: colors[0] },
                { name: 'Training', data: [8,12,10,6,9,11,8,5], color: colors[1] },
                { name: 'CAPAs', data: [3,5,4,2,4,6,3,2], color: colors[2] }
            ]
        }));

        // ---- 34. Item Series (Parliament) ----
        s(Highcharts.chart('sample-item', {
            chart: { type: 'item' }, title: { text: 'Item Series (Parliament)' },
            credits: { enabled: false },
            legend: { labelFormat: '{name} ({y})' },
            series: [{ name: 'Seats', keys: ['name', 'y', 'color'],
                data: [
                    ['Compliant', 45, '#4CAF50'],
                    ['Minor NC', 15, '#FF9800'],
                    ['Major NC', 8, '#F44336'],
                    ['Not Audited', 12, '#9E9E9E']
                ],
                dataLabels: { enabled: false },
                center: ['50%', '88%'], size: '170%',
                startAngle: -100, endAngle: 100
            }]
        }));

        // ---- 35. Variwide ----
        s(Highcharts.chart('sample-variwide', {
            chart: { type: 'variwide' }, title: { text: 'Variwide Chart' },
            credits: { enabled: false },
            xAxis: { type: 'category' },
            yAxis: { title: { text: 'Score' } },
            series: [{ name: 'Department Score', colorByPoint: true,
                data: [
                    { name: 'Safety', y: 85, z: 50 },
                    { name: 'Quality', y: 72, z: 35 },
                    { name: 'Environment', y: 90, z: 20 },
                    { name: 'Compliance', y: 65, z: 40 },
                    { name: 'Training', y: 78, z: 25 }
                ],
                tooltip: { pointFormat: 'Score: <b>{point.y}</b><br>Weight: <b>{point.z}</b>' }
            }]
        }));

        // =============================================
        // BATCH 2: Additional Chart Types (36-52)
        // =============================================

        // ---- 36. X-Range ----
        var now = Date.now();
        s(Highcharts.chart('sample-xrange', {
            chart: { type: 'xrange' }, title: { text: 'X-Range Chart' },
            credits: { enabled: false },
            xAxis: { type: 'datetime' },
            yAxis: { title: { text: '' }, categories: ['Design', 'Development', 'Testing', 'Deployment'], reversed: true },
            series: [{ name: 'Tasks', pointPadding: 0, groupPadding: 0, borderColor: 'gray', pointWidth: 20,
                data: [
                    { x: now, x2: now + 3*86400000, y: 0, color: colors[0] },
                    { x: now + 2*86400000, x2: now + 8*86400000, y: 1, color: colors[1] },
                    { x: now + 6*86400000, x2: now + 10*86400000, y: 2, color: colors[2] },
                    { x: now + 9*86400000, x2: now + 12*86400000, y: 3, color: colors[3] }
                ],
                dataLabels: { enabled: true, format: '{point.yCategory}' }
            }]
        }));

        // ---- 37. Gantt ----
        s(Highcharts.ganttChart('sample-gantt', {
            title: { text: 'Gantt Chart' }, credits: { enabled: false },
            xAxis: { currentDateIndicator: true },
            series: [{ name: 'Project', data: [
                { name: 'Risk Assessment', start: now, end: now + 5*86400000, completed: 0.8, y: 0 },
                { name: 'Internal Audit', start: now + 3*86400000, end: now + 9*86400000, completed: 0.5, y: 1 },
                { name: 'Training Plan', start: now + 7*86400000, end: now + 14*86400000, completed: 0.2, y: 2 },
                { name: 'Management Review', start: now + 12*86400000, end: now + 16*86400000, completed: 0, y: 3 },
                { name: 'Certification', start: now + 15*86400000, end: now + 20*86400000, completed: 0, y: 4 }
            ] }]
        }));

        // ---- 38. Organization Chart ----
        s(Highcharts.chart('sample-org', {
            chart: { height: 350, inverted: true }, title: { text: 'Organization Chart' },
            credits: { enabled: false },
            series: [{ type: 'organization', name: 'GRC Team', keys: ['from', 'to'],
                data: [
                    ['CEO', 'GRC Director'],
                    ['GRC Director', 'Risk Manager'],
                    ['GRC Director', 'Compliance Officer'],
                    ['GRC Director', 'Audit Manager'],
                    ['Risk Manager', 'Risk Analyst'],
                    ['Audit Manager', 'Internal Auditor'],
                    ['Compliance Officer', 'Training Lead']
                ],
                colorByPoint: false, color: '#2196F3', borderColor: '#1565C0',
                dataLabels: { color: 'white' },
                nodes: [
                    { id: 'CEO', title: 'CEO', color: '#1565C0' },
                    { id: 'GRC Director', title: 'Director', color: '#1976D2' },
                    { id: 'Risk Manager', title: 'Manager' },
                    { id: 'Compliance Officer', title: 'Officer' },
                    { id: 'Audit Manager', title: 'Manager' }
                ]
            }]
        }));

        // ---- 39. Tree Graph ----
        s(Highcharts.chart('sample-treegraph', {
            chart: { height: 350 }, title: { text: 'Tree Graph' },
            credits: { enabled: false },
            series: [{ type: 'treegraph', name: 'Hierarchy',
                data: [
                    { id: 'GRC', parent: '' },
                    { id: 'Risk', parent: 'GRC' },
                    { id: 'Compliance', parent: 'GRC' },
                    { id: 'Audit', parent: 'GRC' },
                    { id: 'OHS Risk', parent: 'Risk' },
                    { id: 'Env Risk', parent: 'Risk' },
                    { id: 'ISO 9001', parent: 'Compliance' },
                    { id: 'ISO 14001', parent: 'Compliance' },
                    { id: 'Internal', parent: 'Audit' },
                    { id: 'External', parent: 'Audit' }
                ],
                dataLabels: { format: '{point.id}', style: { fontSize: '10px' } },
                marker: { radius: 6 }
            }]
        }));

        // ---- 40. Arc Diagram ----
        s(Highcharts.chart('sample-arcdiagram', {
            title: { text: 'Arc Diagram' }, credits: { enabled: false },
            series: [{ type: 'arcdiagram', name: 'Connections',
                keys: ['from', 'to', 'weight'],
                data: [
                    ['Risk', 'Audit', 5],['Risk', 'Incident', 4],
                    ['Audit', 'CAPA', 6],['Incident', 'CAPA', 5],
                    ['CAPA', 'Training', 3],['Training', 'Compliance', 4],
                    ['Compliance', 'Risk', 2],['Audit', 'Compliance', 3]
                ],
                dataLabels: { enabled: true, rotation: 0, y: -15, style: { fontSize: '9px' } }
            }]
        }));

        // ---- 41. Dumbbell ----
        s(Highcharts.chart('sample-dumbbell', {
            chart: { type: 'dumbbell', inverted: true }, title: { text: 'Dumbbell Chart' },
            credits: { enabled: false },
            xAxis: { type: 'category' },
            yAxis: { title: { text: 'Score' } },
            legend: { enabled: false },
            series: [{ name: 'Before vs After',
                data: [
                    { name: 'Safety', low: 55, high: 85 },
                    { name: 'Quality', low: 60, high: 72 },
                    { name: 'Environment', low: 45, high: 90 },
                    { name: 'Compliance', low: 50, high: 65 },
                    { name: 'Training', low: 40, high: 78 }
                ]
            }]
        }));

        // ---- 42. Lollipop ----
        s(Highcharts.chart('sample-lollipop', {
            chart: { type: 'lollipop' }, title: { text: 'Lollipop Chart' },
            credits: { enabled: false },
            xAxis: { type: 'category' },
            yAxis: { title: { text: 'Score' } },
            series: [{ name: 'Department Score', colorByPoint: true,
                data: [
                    { name: 'Safety', y: 85 },{ name: 'Quality', y: 72 },
                    { name: 'Environment', y: 90 },{ name: 'Compliance', y: 65 },
                    { name: 'Training', y: 78 },{ name: 'HSE', y: 82 }
                ]
            }]
        }));

        // ---- 43. Pareto ----
        s(Highcharts.chart('sample-pareto', {
            chart: { type: 'column' }, title: { text: 'Pareto Chart' },
            credits: { enabled: false },
            xAxis: { categories: ['Unsafe Acts', 'Equipment Fail', 'Housekeeping', 'PPE Missing', 'Training Gap', 'Chemical Spill', 'Fire Hazard'] },
            yAxis: [{ title: { text: 'Count' } },
                    { title: { text: 'Cumulative %' }, opposite: true, max: 100 }],
            series: [
                { type: 'pareto', name: 'Cumulative %', yAxis: 1, baseSeries: 1, zIndex: 10, color: colors[3] },
                { name: 'Incidents', type: 'column', zIndex: 2, color: colors[0],
                    data: [35, 25, 18, 12, 8, 5, 3] }
            ]
        }));

        // ---- 44. Histogram ----
        s(Highcharts.chart('sample-histogram', {
            title: { text: 'Histogram' }, credits: { enabled: false },
            xAxis: [{ title: { text: 'Data' }, visible: false },
                    { title: { text: 'Score Distribution' }, opposite: true }],
            yAxis: [{ title: { text: 'Frequency' } }],
            series: [
                { name: 'Histogram', type: 'histogram', xAxis: 1, baseSeries: 's1', zIndex: 5, color: colors[0] },
                { name: 'Raw Data', type: 'scatter', data: [45,55,62,70,48,52,58,65,72,80,42,50,55,60,68,75,82,44,53,59,63,71,78,85,47,56,61,67,73,79], id: 's1', visible: false }
            ]
        }));

        // ---- 45. Bell Curve ----
        s(Highcharts.chart('sample-bellcurve', {
            title: { text: 'Bell Curve' }, credits: { enabled: false },
            xAxis: [{ title: { text: 'Data' }, visible: false },
                    { title: { text: 'Bell Curve' }, opposite: true }],
            yAxis: [{ title: { text: 'Density' } }],
            series: [
                { name: 'Bell Curve', type: 'bellcurve', xAxis: 1, baseSeries: 'bc1', zIndex: 5, color: colors[1] },
                { name: 'Raw Data', type: 'scatter', data: [50,52,55,58,60,62,63,65,66,68,70,71,72,73,74,75,76,78,80,82,85,88,90,58,62,65,70,72,75,78], id: 'bc1', visible: false }
            ]
        }));

        // ---- 46. Dot Plot ----
        s(Highcharts.chart('sample-dotplot', {
            chart: { type: 'dotplot' }, title: { text: 'Dot Plot' },
            credits: { enabled: false },
            xAxis: { categories: ['Safety', 'Quality', 'Environment', 'Compliance'] },
            yAxis: { title: { text: 'Score' } },
            series: [{ name: 'Q1', data: [70, 65, 80, 75], color: colors[0] },
                     { name: 'Q2', data: [78, 70, 85, 80], color: colors[1] }]
        }));

        // ---- 47. Parallel Coordinates ----
        s(Highcharts.chart('sample-parallel', {
            chart: { type: 'spline', parallelCoordinates: true, parallelAxes: { lineWidth: 2 } },
            title: { text: 'Parallel Coordinates' }, credits: { enabled: false },
            xAxis: { categories: ['Safety', 'Quality', 'Environment', 'Cost', 'Delivery'], offset: 10 },
            yAxis: [{ min: 0, max: 100 },{ min: 0, max: 100 },{ min: 0, max: 100 },{ min: 0, max: 100 },{ min: 0, max: 100 }],
            series: [
                { name: 'Dept A', data: [85, 70, 90, 60, 75], color: colors[0] },
                { name: 'Dept B', data: [70, 85, 65, 80, 90], color: colors[1] },
                { name: 'Dept C', data: [60, 75, 80, 70, 85], color: colors[2] },
                { name: 'Dept D', data: [90, 65, 55, 85, 70], color: colors[3] }
            ]
        }));

        // ---- 48. Variable Pie ----
        s(Highcharts.chart('sample-variablepie', {
            chart: { type: 'variablepie' }, title: { text: 'Variable Pie' },
            credits: { enabled: false },
            tooltip: { pointFormat: '{point.name}: <b>{point.y}</b> (Weight: {point.z})' },
            series: [{ name: 'Departments', minPointSize: 10, innerSize: '20%', zMin: 0,
                data: [
                    { name: 'Safety', y: 85, z: 50, color: colors[0] },
                    { name: 'Quality', y: 72, z: 35, color: colors[1] },
                    { name: 'Environment', y: 90, z: 20, color: colors[2] },
                    { name: 'Compliance', y: 65, z: 45, color: colors[3] },
                    { name: 'Training', y: 78, z: 30, color: colors[4] }
                ]
            }]
        }));

        // ---- 49. Cylinder (3D) ----
        s(Highcharts.chart('sample-cylinder', {
            chart: { type: 'cylinder', options3d: { enabled: true, alpha: 15, beta: 15, depth: 50, viewDistance: 25 } },
            title: { text: 'Cylinder Chart (3D)' }, credits: { enabled: false },
            xAxis: { categories: cats },
            yAxis: { title: { text: 'Value' } },
            plotOptions: { cylinder: { depth: 25, colorByPoint: true } },
            series: [{ name: 'Output', data: [40, 55, 48, 65, 58, 72], showInLegend: false }]
        }));

        // ---- 50. Funnel 3D ----
        s(Highcharts.chart('sample-funnel3d', {
            chart: { type: 'funnel3d', options3d: { enabled: true, alpha: 10, depth: 50, viewDistance: 50 } },
            title: { text: 'Funnel 3D' }, credits: { enabled: false },
            plotOptions: { series: { dataLabels: { enabled: true, format: '<b>{point.name}</b> ({point.y:,.0f})' },
                neckWidth: '30%', neckHeight: '25%', width: '80%' } },
            series: [{ name: 'Pipeline', data: [
                ['Leads', 1200],['Qualified', 800],['Proposals', 450],['Negotiations', 200],['Won', 120]
            ] }]
        }));

        // ---- 51. Pyramid 3D ----
        s(Highcharts.chart('sample-pyramid3d', {
            chart: { type: 'pyramid3d', options3d: { enabled: true, alpha: 10, depth: 50, viewDistance: 50 } },
            title: { text: 'Pyramid 3D' }, credits: { enabled: false },
            plotOptions: { series: { dataLabels: { enabled: true, format: '<b>{point.name}</b> ({point.y:,.0f})' },
                width: '60%', height: '80%' } },
            series: [{ name: 'Hierarchy', data: [
                ['Executive', 5],['Senior Mgmt', 15],['Middle Mgmt', 45],['Team Leads', 120],['Staff', 350]
            ] }]
        }));

        // ---- 52. Tilemap ----
        s(Highcharts.chart('sample-tilemap', {
            chart: { type: 'tilemap', inverted: true, height: '300px' },
            title: { text: 'Tilemap' }, credits: { enabled: false },
            xAxis: { visible: false }, yAxis: { visible: false },
            colorAxis: { dataClasses: [
                { from: 0, to: 3, color: '#F44336', name: 'Low' },
                { from: 3, to: 6, color: '#FF9800', name: 'Medium' },
                { from: 6, to: 10, color: '#4CAF50', name: 'High' }
            ] },
            series: [{ name: 'Score', data: [
                { name: 'A1', x: 0, y: 0, value: 8 },{ name: 'A2', x: 0, y: 1, value: 5 },{ name: 'A3', x: 0, y: 2, value: 2 },
                { name: 'B1', x: 1, y: 0, value: 7 },{ name: 'B2', x: 1, y: 1, value: 4 },{ name: 'B3', x: 1, y: 2, value: 9 },
                { name: 'C1', x: 2, y: 0, value: 3 },{ name: 'C2', x: 2, y: 1, value: 6 },{ name: 'C3', x: 2, y: 2, value: 1 }
            ],
            dataLabels: { enabled: true, format: '{point.name}<br>{point.value}' }
            }]
        }));

        abp.notify.success('All 52 chart types rendered!');
    }

    // ========================================
    // PUBLIC API
    // ========================================
    return {
        init: init,
        showAllSampleCharts: showAllSampleCharts
    };

})();
