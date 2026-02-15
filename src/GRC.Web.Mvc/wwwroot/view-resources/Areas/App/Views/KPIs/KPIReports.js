/**
 * KPIReports.js
 * KPI Reporting System - Similar to SimpleKPI
 * Provides comprehensive reporting with filters, visualizations, and export
 */

(function ($) {
    var _kpiService = abp.services.app.kPIs;
    var _kpiCategoryService = abp.services.app.kPICategories;
    var _orgUnitService = abp.services.app.organizationUnit;

    var currentReportConfig = null;
    var reportCharts = [];

    /**
     * Initialize KPI Reports module
     */
    function init() {
        console.log('Initializing KPI Reports...');

        loadKPIList();
        loadDepartments();
        loadCategories();
        initializeDateRangePicker();
        initializeMultiselect();
        attachEventHandlers();

        // Set default date range to "This Month"
        setQuickDateRange('thisMonth');
    }

    /**
     * Load KPI list for selection
     */
    function loadKPIList() {
        _kpiService.getAll({
            maxResultCount: 1000,
            skipCount: 0
        }).done(function (result) {
            var $select = $('#ReportKPISelector');
            $select.empty();

            result.items.forEach(function (kpi) {
                $select.append(new Option(kpi.kpi.kpiName, kpi.kpi.id));
            });

            // Reinitialize multiselect
            $select.multiselect('rebuild');
        }).fail(function (error) {
            abp.notify.error('Failed to load KPIs: ' + (error.message || 'Unknown error'));
        });
    }

    /**
     * Load departments/organization units
     */
    function loadDepartments() {
        _orgUnitService.getOrganizationUnits({}).done(function (result) {
            var $select = $('#ReportDepartment');

            if (result && result.items) {
                result.items.forEach(function (ou) {
                    $select.append(new Option(ou.displayName, ou.id));
                });
            }
        }).fail(function (error) {
            console.error('Failed to load departments:', error);
        });
    }

    /**
     * Load KPI categories
     */
    function loadCategories() {
        _kpiCategoryService.getAll({
            maxResultCount: 100,
            skipCount: 0
        }).done(function (result) {
            var $select = $('#ReportCategory');

            result.items.forEach(function (cat) {
                $select.append(new Option(cat.kpiCategory.name, cat.kpiCategory.id));
            });
        }).fail(function (error) {
            console.error('Failed to load categories:', error);
        });
    }

    /**
     * Initialize Bootstrap Multiselect for KPI selection
     */
    function initializeMultiselect() {
        $('#ReportKPISelector').multiselect({
            enableFiltering: true,
            enableCaseInsensitiveFiltering: true,
            buttonWidth: '100%',
            maxHeight: 300,
            numberDisplayed: 3,
            nonSelectedText: 'Select KPIs...',
            nSelectedText: ' KPIs selected',
            allSelectedText: 'All KPIs selected',
            includeSelectAllOption: true,
            selectAllText: 'Select All',
            filterPlaceholder: 'Search KPIs...'
        });
    }

    /**
     * Initialize Date Range Picker
     */
    function initializeDateRangePicker() {
        $('#ReportDateRange').daterangepicker({
            opens: 'left',
            autoUpdateInput: false,
            locale: {
                cancelLabel: 'Clear',
                format: 'YYYY-MM-DD'
            }
        });

        $('#ReportDateRange').on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD') + ' - ' + picker.endDate.format('YYYY-MM-DD'));
            // Clear quick date range selection when custom range is picked
            $('#QuickDateRange').val('');
        });

        $('#ReportDateRange').on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });
    }

    /**
     * Attach event handlers
     */
    function attachEventHandlers() {
        // Quick date range selection
        $('#QuickDateRange').on('change', function () {
            var value = $(this).val();
            if (value) {
                setQuickDateRange(value);
            }
        });

        // Generate report button
        $('#GenerateReportBtn').on('click', function () {
            generateReport();
        });

        // Export buttons
        $('#ExportReportPDFBtn').on('click', function () {
            exportReportToPDF();
        });

        $('#ExportReportExcelBtn').on('click', function () {
            exportReportToExcel();
        });

        $('#EmailReportBtn').on('click', function () {
            emailReport();
        });

        // Save template button
        $('#SaveCurrentReportBtn').on('click', function () {
            saveReportTemplate();
        });

        // Report type change - show/hide 3D option for comparison
        $('input[name="reportType"]').on('change', function () {
            var reportType = $(this).val();
            if (reportType === 'comparison') {
                $('#Report3DSection').show();
            } else {
                $('#Report3DSection').hide();
                $('#ReportEnable3D').prop('checked', false);
            }
        });

        // Dark mode / 3D toggle - re-generate if report already visible
        $('#ReportDarkMode, #ReportEnable3D').on('change', function () {
            if (currentReportConfig && $('#ReportContentContainer').is(':visible')) {
                generateReport();
            }
        });
    }

    /**
     * Set quick date range
     */
    function setQuickDateRange(range) {
        var startDate, endDate;
        var today = moment();

        switch (range) {
            case 'today':
                startDate = today.clone();
                endDate = today.clone();
                break;
            case 'yesterday':
                startDate = today.clone().subtract(1, 'days');
                endDate = today.clone().subtract(1, 'days');
                break;
            case 'thisWeek':
                startDate = today.clone().startOf('week');
                endDate = today.clone().endOf('week');
                break;
            case 'lastWeek':
                startDate = today.clone().subtract(1, 'week').startOf('week');
                endDate = today.clone().subtract(1, 'week').endOf('week');
                break;
            case 'thisMonth':
                startDate = today.clone().startOf('month');
                endDate = today.clone().endOf('month');
                break;
            case 'lastMonth':
                startDate = today.clone().subtract(1, 'month').startOf('month');
                endDate = today.clone().subtract(1, 'month').endOf('month');
                break;
            case 'thisQuarter':
                startDate = today.clone().startOf('quarter');
                endDate = today.clone().endOf('quarter');
                break;
            case 'lastQuarter':
                startDate = today.clone().subtract(1, 'quarter').startOf('quarter');
                endDate = today.clone().subtract(1, 'quarter').endOf('quarter');
                break;
            case 'thisYear':
                startDate = today.clone().startOf('year');
                endDate = today.clone().endOf('year');
                break;
            case 'lastYear':
                startDate = today.clone().subtract(1, 'year').startOf('year');
                endDate = today.clone().subtract(1, 'year').endOf('year');
                break;
            case 'last7Days':
                startDate = today.clone().subtract(7, 'days');
                endDate = today.clone();
                break;
            case 'last30Days':
                startDate = today.clone().subtract(30, 'days');
                endDate = today.clone();
                break;
            case 'last90Days':
                startDate = today.clone().subtract(90, 'days');
                endDate = today.clone();
                break;
            case 'last12Months':
                startDate = today.clone().subtract(12, 'months');
                endDate = today.clone();
                break;
            default:
                return;
        }

        $('#ReportDateRange').val(startDate.format('YYYY-MM-DD') + ' - ' + endDate.format('YYYY-MM-DD'));
    }

    /**
     * Get current report configuration
     */
    function getReportConfiguration() {
        var kpiIds = $('#ReportKPISelector').val();
        var dateRange = $('#ReportDateRange').val();
        var reportType = $('input[name="reportType"]:checked').val();
        var frequency = $('#ReportFrequency').val();
        var department = $('#ReportDepartment').val();
        var category = $('#ReportCategory').val();

        // Validate
        if (!kpiIds || kpiIds.length === 0) {
            abp.notify.warn('Please select at least one KPI');
            return null;
        }

        if (!dateRange) {
            abp.notify.warn('Please select a date range');
            return null;
        }

        // Parse date range
        var dates = dateRange.split(' - ');
        var startDate = dates[0];
        var endDate = dates[1];
        debugger
        return {
            kpiIds: kpiIds,
            startDate: startDate,
            endDate: endDate,
            reportType: reportType,
            frequency: frequency,
            department: department,
            category: category,
            includeCharts: $('#IncludeCharts').is(':checked'),
            includeTables: $('#IncludeTables').is(':checked'),
            includeTargets: $('#IncludeTargets').is(':checked'),
            includeRAG: $('#IncludeRAG').is(':checked')
        };
    }

    /**
     * Generate report based on configuration
     */
    function generateReport() {
        var config = getReportConfiguration();
        if (!config) return;
        debugger

        currentReportConfig = config;

        // Show loading state
        $('#ReportEmptyState').hide();
        $('#ReportContentContainer').hide();
        $('#ReportLoadingState').show();

        // Clear previous charts
        reportCharts.forEach(function (chart) {
            if (chart) chart.destroy();
        });
        reportCharts = [];
        debugger
        // Load data for each selected KPI
        var promises = config.kpiIds.map(function (kpiId) {
            return _kpiService.getKPIChartDataV2({
                kPIId: parseInt(kpiId),
                chartType: 'line',
                startDate: config.startDate,
                endDate: config.endDate,
                frequency: config.frequency,
                drilldownLevel: 'Month',
                showTarget: config.includeTargets,
                showAverage: true,
                showDataLabels: false
            });
        });

        $.when.apply($, promises).done(function () {
            var results = arguments.length === 1 ? [arguments[0]] : Array.prototype.map.call(arguments, function (arg) { return arg[0]; });

            renderReport(results, config);

            $('#ReportLoadingState').hide();
            $('#ReportContentContainer').show();

            abp.notify.success('Report generated successfully');
        }).fail(function (error) {
            $('#ReportLoadingState').hide();
            $('#ReportEmptyState').show();
            abp.notify.error('Failed to generate report: ' + (error.message || 'Unknown error'));
        });
    }

    /**
     * Render complete report
     */
    function renderReport(kpiDataArray, config) {
        // Update report header
        updateReportHeader(config);

        // Generate summary cards
        if (config.reportType === 'summary' || config.reportType === 'performance') {
            generateSummaryCards(kpiDataArray);
        }

        // Generate charts
        if (config.includeCharts) {
            generateReportCharts(kpiDataArray, config);
        } else {
            $('#ReportChartsContainer').empty();
        }

        // Generate data tables
        if (config.includeTables) {
            generateDataTables(kpiDataArray, config);
        } else {
            $('#ReportTablesContainer').empty();
        }
    }

    /**
     * Update report header
     */
    function updateReportHeader(config) {
        var reportTypeNames = {
            'summary': 'KPI Summary Report',
            'trend': 'KPI Trend Analysis Report',
            'comparison': 'KPI Comparison Report',
            'performance': 'KPI Performance Report',
            'detailed': 'Detailed KPI Data Report'
        };

        $('#ReportTitle').text(reportTypeNames[config.reportType] || 'KPI Report');
        $('#ReportSubtitle').html('Generated on <span id="ReportDate">' + moment().format('MMMM DD, YYYY [at] HH:mm') + '</span>');
        $('#ReportPeriod').text(config.startDate + ' to ' + config.endDate + ' (' + config.frequency + ')');
    }

    /**
     * Generate summary cards
     */
    function generateSummaryCards(kpiDataArray) {
        var $container = $('#ReportSummaryCards');
        $container.empty();

        kpiDataArray.forEach(function (kpiData) {
            // Calculate latest value, target, achievement
            var latestValue = 0;
            var targetValue = kpiData.targetValue || 0;

            if (kpiData.series && kpiData.series[0] && kpiData.series[0].data.length > 0) {
                var lastPoint = kpiData.series[0].data[kpiData.series[0].data.length - 1];
                latestValue = lastPoint[1];
            }

            var achievement = targetValue > 0 ? ((latestValue / targetValue) * 100).toFixed(1) : 0;
            var statusClass = achievement >= 100 ? 'success' : (achievement >= 80 ? 'warning' : 'danger');
            var statusIcon = achievement >= 100 ? 'check-circle' : (achievement >= 80 ? 'exclamation-triangle' : 'exclamation-circle');

            var cardHtml =
                '<div class="col-md-4 mb-3">' +
                '<div class="card report-summary-card">' +
                '<div class="card-body">' +
                '<h5 class="card-title text-truncate" title="' + kpiData.kpiName + '">' + kpiData.kpiName + '</h5>' +
                '<div class="row">' +
                '<div class="col-6">' +
                '<p class="text-muted mb-1">Current</p>' +
                '<h3 class="mb-0">' + KPIChartService.formatValue(latestValue, kpiData.metric) + '</h3>' +
                '</div>' +
                '<div class="col-6">' +
                '<p class="text-muted mb-1">Target</p>' +
                '<h3 class="mb-0">' + KPIChartService.formatValue(targetValue, kpiData.metric) + '</h3>' +
                '</div>' +
                '</div>' +
                '<hr/>' +
                '<div class="d-flex justify-content-between align-items-center">' +
                '<span class="badge1 badge-' + statusClass + '">' +
                '<i class="fas fa-' + statusIcon + ' mr-1"></i>' + achievement + '% Achieved' +
                '</span>' +
                '<small class="text-muted">' + kpiData.metric + '</small>' +
                '</div>' +
                '</div>' +
                '</div>' +
                '</div>';

            $container.append(cardHtml);
        });
    }

    /**
     * Build chart options from report display toggles (dark mode, 3D)
     */
    function getReportChartOptions() {
        var opts = {};
        // Dark mode
        if ($('#ReportDarkMode').is(':checked')) {
            opts.chart = { backgroundColor: '#2b2b2b', style: { color: '#e0e0e0' } };
            opts.title = { style: { color: '#e0e0e0' } };
            opts.subtitle = { style: { color: '#aaa' } };
            opts.xAxis = {
                labels: { style: { color: '#ccc' } },
                gridLineColor: '#444', lineColor: '#555', tickColor: '#555'
            };
            opts.yAxis = {
                labels: { style: { color: '#ccc' } },
                gridLineColor: '#444',
                title: { style: { color: '#ccc' } }
            };
            opts.legend = { itemStyle: { color: '#ccc' }, itemHoverStyle: { color: '#fff' } };
            opts.tooltip = { backgroundColor: '#333', style: { color: '#e0e0e0' }, borderColor: '#555' };
        }
        return opts;
    }

    /**
     * Generate report charts
     */
    function generateReportCharts(kpiDataArray, config) {
        var $container = $('#ReportChartsContainer');
        $container.empty();

        // Show 3D toggle for comparison (column-based) reports
        if (config.reportType === 'comparison' && kpiDataArray.length > 1) {
            $('#Report3DSection').show();
        } else {
            $('#Report3DSection').hide();
            $('#ReportEnable3D').prop('checked', false);
        }

        if (config.reportType === 'comparison' && kpiDataArray.length > 1) {
            // Multi-series comparison chart
            generateComparisonChart(kpiDataArray, $container);
        } else {
            // Individual charts for each KPI
            var chartOpts = getReportChartOptions();
            kpiDataArray.forEach(function (kpiData, index) {
                var chartId = 'ReportChart_' + index;
                var chartHtml =
                    '<div class="report-chart-container">' +
                    '<h5 class="mb-3">' + kpiData.kpiName + '</h5>' +
                    '<div id="' + chartId + '" style="height: 400px;"></div>' +
                    '</div>';

                $container.append(chartHtml);

                // Create chart using KPIChartService with display options
                var chart = KPIChartService.createLineChart(chartId, kpiData, chartOpts);
                reportCharts.push(chart);
            });
        }
    }

    /**
     * Generate comparison chart
     */
    function generateComparisonChart(kpiDataArray, $container) {
        var chartId = 'ReportComparisonChart';
        var chartHtml =
            '<div class="report-chart-container">' +
            '<h5 class="mb-3">KPI Comparison</h5>' +
            '<div id="' + chartId + '" style="height: 500px;"></div>' +
            '</div>';

        $container.append(chartHtml);

        // Prepare multi-series data
        var series = [];
        var categories = kpiDataArray[0].categories || [];

        kpiDataArray.forEach(function (kpiData) {
            series.push({
                name: kpiData.kpiName,
                data: kpiData.series && kpiData.series[0] ? kpiData.series[0].data.map(function (point) {
                    return point[1];
                }) : []
            });
        });

        // Build chart config with dark mode / 3D support
        var chartConfig = {
            chart: { type: 'line', height: 500 },
            title: { text: null },
            xAxis: {
                categories: categories,
                crosshair: true
            },
            yAxis: {
                title: { text: 'Value' }
            },
            legend: {
                align: 'center',
                verticalAlign: 'bottom'
            },
            tooltip: {
                shared: true
            },
            plotOptions: {
                line: {
                    marker: { enabled: true, radius: 4 },
                    lineWidth: 2
                }
            },
            series: series,
            credits: { enabled: false },
            exporting: { enabled: true }
        };

        // Dark mode
        if ($('#ReportDarkMode').is(':checked')) {
            chartConfig.chart.backgroundColor = '#2b2b2b';
            chartConfig.chart.style = { color: '#e0e0e0' };
            chartConfig.xAxis.labels = { style: { color: '#ccc' } };
            chartConfig.xAxis.gridLineColor = '#444';
            chartConfig.xAxis.lineColor = '#555';
            chartConfig.yAxis.labels = { style: { color: '#ccc' } };
            chartConfig.yAxis.gridLineColor = '#444';
            chartConfig.yAxis.title.style = { color: '#ccc' };
            chartConfig.legend = { itemStyle: { color: '#ccc' }, itemHoverStyle: { color: '#fff' }, align: 'center', verticalAlign: 'bottom' };
            chartConfig.tooltip = { shared: true, backgroundColor: '#333', style: { color: '#e0e0e0' }, borderColor: '#555' };
        }

        // 3D effect for comparison chart
        if ($('#ReportEnable3D').is(':checked')) {
            chartConfig.chart.options3d = { enabled: true, alpha: 15, beta: 15, depth: 50, viewDistance: 25 };
            chartConfig.chart.type = 'column';
            chartConfig.plotOptions.column = { depth: 25 };
        }

        var chart = Highcharts.chart(chartId, chartConfig);

        reportCharts.push(chart);
    }

    /**
     * Generate data tables
     */
    function generateDataTables(kpiDataArray, config) {
        var $container = $('#ReportTablesContainer');
        $container.empty();

        kpiDataArray.forEach(function (kpiData) {
            var tableHtml =
                '<div class="report-chart-container">' +
                '<h5 class="mb-3">' + kpiData.kpiName + ' - Data</h5>' +
                '<div class="table-responsive">' +
                '<table class="table table-bordered table-striped table-hover">' +
                '<thead class="thead-dark">' +
                '<tr>' +
                '<th>Period</th>' +
                '<th>Actual Value</th>' +
                '<th>Target Value</th>' +
                '<th>Achievement %</th>' +
                '<th>Status</th>' +
                '</tr>' +
                '</thead>' +
                '<tbody id="Table_' + kpiData.kpiId + '">' +
                '</tbody>' +
                '</table>' +
                '</div>' +
                '</div>';

            $container.append(tableHtml);

            // Populate table data
            var $tbody = $('#Table_' + kpiData.kpiId);
            var targetValue = kpiData.targetValue || 0;

            if (kpiData.series && kpiData.series[0]) {
                kpiData.series[0].data.forEach(function (point, index) {
                    var period = kpiData.categories[index];
                    var actual = point[1];
                    var achievement = targetValue > 0 ? ((actual / targetValue) * 100).toFixed(1) : 0;
                    var statusClass = achievement >= 100 ? 'success' : (achievement >= 80 ? 'warning' : 'danger');
                    var statusText = achievement >= 100 ? 'Achieved' : (achievement >= 80 ? 'Near Target' : 'Below Target');

                    var row =
                        '<tr>' +
                        '<td>' + period + '</td>' +
                        '<td>' + KPIChartService.formatValue(actual, kpiData.metric) + '</td>' +
                        '<td>' + KPIChartService.formatValue(targetValue, kpiData.metric) + '</td>' +
                        '<td>' + achievement + '%</td>' +
                        '<td><span class="badge1 badge-' + statusClass + '">' + statusText + '</span></td>' +
                        '</tr>';

                    $tbody.append(row);
                });
            }
        });
    }

    /**
     * Export report to PDF
     */
    function exportReportToPDF() {
        if (!currentReportConfig) {
            abp.notify.warn('Please generate a report first');
            return;
        }

        abp.ui.setBusy('#ReportContentContainer');

        var config = currentReportConfig;

        // Capture chart images if charts are included
        if (config.includeCharts) {
            abp.notify.info('Generating charts for PDF...');
            captureChartImages(config.kpiIds).then(function(chartImages) {
                generatePDFWithCharts(config, chartImages);
            }).catch(function(error) {
                console.error('Chart capture error:', error);
                // Continue with PDF generation without charts
                abp.notify.warn('Could not capture charts, continuing without chart images');
                generatePDFWithCharts(config, {});
            });
        } else {
            // No charts requested
            generatePDFWithCharts(config, null);
        }
    }

    /**
     * Capture Highcharts as base64 images
     */
    function captureChartImages(kpiIds) {
        return new Promise(function(resolve, reject) {
            var chartImages = {};
            var capturePromises = [];

            kpiIds.forEach(function(kpiId) {
                // Find the chart for this KPI (charts are stored globally)
                var chartContainer = $('#kpi-chart-' + kpiId);

                if (chartContainer.length > 0 && typeof Highcharts !== 'undefined') {
                    // Get the Highcharts instance
                    var chart = chartContainer.highcharts();

                    if (chart) {
                        var promise = new Promise(function(resolveChart, rejectChart) {
                            try {
                                // Export chart as base64 PNG
                                var svg = chart.getSVG();

                                // Use Highcharts export server to convert SVG to PNG
                                chart.exportChartLocal({
                                    type: 'image/png',
                                    sourceWidth: 800,
                                    sourceHeight: 400
                                }, {}, function() {
                                    // Fallback: use getSVGForExport and convert client-side
                                    var exportingSVG = chart.getSVGForExport();

                                    // Create canvas and convert to base64
                                    convertSVGToBase64(exportingSVG, kpiId).then(function(base64) {
                                        chartImages[kpiId] = base64;
                                        resolveChart();
                                    }).catch(rejectChart);
                                });
                            } catch (e) {
                                console.warn('Could not capture chart for KPI ' + kpiId, e);
                                resolveChart(); // Continue without this chart
                            }
                        });

                        capturePromises.push(promise);
                    }
                }
            });

            if (capturePromises.length === 0) {
                resolve({}); // No charts found
            } else {
                Promise.all(capturePromises).then(function() {
                    resolve(chartImages);
                }).catch(reject);
            }
        });
    }

    /**
     * Convert SVG to Base64 PNG using canvas
     */
    function convertSVGToBase64(svg, kpiId) {
        return new Promise(function(resolve, reject) {
            try {
                var canvas = document.createElement('canvas');
                canvas.width = 800;
                canvas.height = 400;
                var ctx = canvas.getContext('2d');

                var img = new Image();
                img.onload = function() {
                    ctx.drawImage(img, 0, 0);
                    var base64 = canvas.toDataURL('image/png').split(',')[1]; // Remove data:image/png;base64, prefix
                    resolve(base64);
                };
                img.onerror = function(e) {
                    reject(e);
                };
                img.src = 'data:image/svg+xml;base64,' + btoa(unescape(encodeURIComponent(svg)));
            } catch (e) {
                reject(e);
            }
        });
    }

    /**
     * Generate PDF with captured chart images
     */
    function generatePDFWithCharts(config, chartImages) {
        // Call backend PDF export endpoint
        _kpiService.exportKPIReportToPDF({
            kpiIds: config.kpiIds.map(function(id) { return parseInt(id); }),
            startDate: moment(config.startDate).toDate(),
            endDate: moment(config.endDate).toDate(),
            reportType: config.reportType,
            frequency: config.frequency || '',
            departmentId: config.department ? parseInt(config.department) : null,
            categoryId: config.category ? parseInt(config.category) : null,
            includeCharts: config.includeCharts,
            includeTables: config.includeTables,
            includeTargets: config.includeTargets,
            includeRAG: config.includeRAG,
            reportTitle: 'KPI Report - ' + moment(config.startDate).format('MMM YYYY') + ' to ' + moment(config.endDate).format('MMM YYYY'),
            watermark: config.watermark || '', // Optional watermark text
            watermarkAlpha: config.watermarkAlpha || 30, // Watermark opacity
            companyLogoUrl: config.companyLogoUrl || '', // Company logo URL
            baseUrl: window.location.origin, // Base URL for drill-down links
            chartImages: chartImages // Chart images as base64
        }).done(function(result) {
            app.downloadTempFile(result);
            abp.notify.success('PDF generated successfully');
        }).fail(function(error) {
            abp.notify.error('Failed to generate PDF: ' + (error.message || 'Unknown error'));
        }).always(function() {
            abp.ui.clearBusy('#ReportContentContainer');
        });
    }

    /**
     * Export report to Excel
     */
    function exportReportToExcel() {
        if (!currentReportConfig) {
            abp.notify.warn('Please generate a report first');
            return;
        }

        // Use existing GetKPIsToExcel endpoint with report filters
        var config = currentReportConfig;

        _kpiService.getKPIsToExcel({
            filter: '',
            kpiIds: config.kpiIds,
            startDate: config.startDate,
            endDate: config.endDate
        }).done(function (result) {
            app.downloadTempFile(result);
            abp.notify.success('Excel file generated successfully');
        }).fail(function (error) {
            abp.notify.error('Failed to export to Excel: ' + (error.message || 'Unknown error'));
        });
    }

    /**
     * Email report
     */
    function emailReport() {
        if (!currentReportConfig) {
            abp.notify.warn('Please generate a report first');
            return;
        }

        abp.message.prompt('Enter email address to send report:', 'Email Report',
            function (result) {
                if (result) {
                    abp.notify.info('Email report functionality will be implemented');

                    // TODO: Implement email functionality
                    /*
                    _kpiService.emailReport({
                        configuration: currentReportConfig,
                        emailAddress: result
                    }).done(function() {
                        abp.notify.success('Report sent successfully');
                    });
                    */
                }
            }
        );
    }

    /**
     * Save report template
     */
    function saveReportTemplate() {
        var config = getReportConfiguration();
        if (!config) return;

        abp.message.prompt('Enter a name for this report template:', 'Save Report Template',
            function (result) {
                if (result) {
                    // Save to localStorage for now
                    // TODO: Implement server-side template storage
                    var templates = JSON.parse(localStorage.getItem('kpiReportTemplates') || '[]');
                    templates.push({
                        name: result,
                        config: config,
                        createdDate: new Date().toISOString()
                    });
                    localStorage.setItem('kpiReportTemplates', JSON.stringify(templates));

                    abp.notify.success('Report template saved');
                    loadSavedTemplates();
                }
            }
        );
    }

    /**
     * Load saved report templates
     */
    function loadSavedTemplates() {
        var templates = JSON.parse(localStorage.getItem('kpiReportTemplates') || '[]');
        var $container = $('#SavedReportsContainer');

        if (templates.length === 0) {
            $container.html('<p class="text-muted text-center p-3"><i class="fal fa-inbox mr-2"></i>No saved templates yet.</p>');
            return;
        }

        $container.empty();

        templates.forEach(function (template, index) {
            var templateHtml =
                '<div class="card mb-2">' +
                '<div class="card-body">' +
                '<div class="d-flex justify-content-between">' +
                '<div>' +
                '<h6 class="mb-1">' + template.name + '</h6>' +
                '<small class="text-muted">Created: ' + moment(template.createdDate).format('MMM DD, YYYY') + '</small>' +
                '</div>' +
                '<div>' +
                '<button class="btn btn-sm btn-primary load-template" data-index="' + index + '"><i class="fal fa-play"></i> Load</button>' +
                '<button class="btn btn-sm btn-danger delete-template ml-1" data-index="' + index + '"><i class="fal fa-trash"></i></button>' +
                '</div>' +
                '</div>' +
                '</div>' +
                '</div>';

            $container.append(templateHtml);
        });

        // Attach handlers
        $('.load-template').on('click', function () {
            var index = $(this).data('index');
            loadTemplate(templates[index].config);
        });

        $('.delete-template').on('click', function () {
            var index = $(this).data('index');
            templates.splice(index, 1);
            localStorage.setItem('kpiReportTemplates', JSON.stringify(templates));
            loadSavedTemplates();
            abp.notify.success('Template deleted');
        });
    }

    /**
     * Load a saved template
     */
    function loadTemplate(config) {
        $('#ReportKPISelector').val(config.kpiIds).multiselect('refresh');
        $('#ReportDateRange').val(config.startDate + ' - ' + config.endDate);
        $('input[name="reportType"][value="' + config.reportType + '"]').prop('checked', true).trigger('change');
        $('#ReportFrequency').val(config.frequency);
        $('#ReportDepartment').val(config.department);
        $('#ReportCategory').val(config.category);
        $('#IncludeCharts').prop('checked', config.includeCharts);
        $('#IncludeTables').prop('checked', config.includeTables);
        $('#IncludeTargets').prop('checked', config.includeTargets);
        $('#IncludeRAG').prop('checked', config.includeRAG);

        abp.notify.success('Template loaded successfully');
    }

    // Public API
    window.KPIReports = {
        init: init,
        generateReport: generateReport,
        exportToPDF: exportReportToPDF,
        exportToExcel: exportReportToExcel
    };

})(jQuery);
