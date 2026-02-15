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
    // PUBLIC API
    // ========================================
    return {
        init: init
    };

})();
