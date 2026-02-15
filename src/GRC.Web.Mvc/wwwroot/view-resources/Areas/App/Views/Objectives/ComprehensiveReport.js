(function () {
    'use strict';

    var originalHierarchyData = null;
    var departmentChart = null;
    var statusChart = null;

    $(document).ready(function () {
        // Store original data
        if (typeof hierarchyData !== 'undefined' && hierarchyData !== null) {
            originalHierarchyData = JSON.parse(JSON.stringify(hierarchyData));
            console.log('Hierarchy data loaded:', originalHierarchyData.length, 'items');
        } else {
            originalHierarchyData = [];
            console.log('No hierarchy data available');
        }
        debugger;
        initDatePickers();
        initCharts();
        initEventHandlers();

        // Auto-load objectives on page load
        setTimeout(function() {
            filterAndRenderReport();
        }, 300);
    });

    // Helper to get property value (handles both camelCase and PascalCase)
    function getProp(obj, propName) {
        if (!obj) return null;
        var camelCase = propName.charAt(0).toLowerCase() + propName.slice(1);
        var pascalCase = propName.charAt(0).toUpperCase() + propName.slice(1);
        return obj[camelCase] !== undefined ? obj[camelCase] : obj[pascalCase];
    }

    // Initialize Date Pickers
    function initDatePickers() {
        var locale = abp.localization.currentLanguage.name || 'en';

        $('#fromDatePicker').datetimepicker({
            locale: locale,
            format: 'L',
            useCurrent: false
        });

        $('#toDatePicker').datetimepicker({
            locale: locale,
            format: 'L',
            useCurrent: false
        });

        $("#fromDatePicker").on("change.datetimepicker", function (e) {
            $('#toDatePicker').datetimepicker('minDate', e.date);
        });
        $("#toDatePicker").on("change.datetimepicker", function (e) {
            $('#fromDatePicker').datetimepicker('maxDate', e.date);
        });
    }

    function getDateFilter(element) {
        var dateVal = element.data("DateTimePicker");
        if (!dateVal || !dateVal.date()) {
            return null;
        }
        return dateVal.date().toDate();
    }

    // Initialize Charts
    function initCharts() {
        initDepartmentChart();
        initStatusChart();
    }

    function initDepartmentChart() {
        if (typeof departmentCounts === 'undefined' || !departmentCounts || departmentCounts.length === 0) {
            $('#chartDepartment').html('<div class="text-center text-muted py-5"><i class="fas fa-chart-pie fa-3x mb-3 d-block"></i>No data available</div>');
            return;
        }

        var colors = ['#000080', '#4169E1', '#6495ED', '#00CED1', '#20B2AA', '#3CB371', '#9370DB', '#FF6347'];
        var pieData = [];
        for (var i = 0; i < departmentCounts.length; i++) {
            pieData.push({ name: departmentLabels[i] || 'Unknown', y: departmentCounts[i], color: colors[i % colors.length] });
        }

        departmentChart = Highcharts.chart('chartDepartment', {
            chart: { type: 'pie', options3d: { enabled: true, alpha: 45, beta: 0 }, height: 260 },
            title: { text: '' },
            credits: { enabled: false },
            plotOptions: { pie: { depth: 45, allowPointSelect: true, cursor: 'pointer', dataLabels: { enabled: true, format: '{point.name}: {point.percentage:.1f}%', style: { fontSize: '11px' } }, showInLegend: true } },
            legend: { layout: 'horizontal', align: 'center', verticalAlign: 'bottom', itemStyle: { fontSize: '11px' } },
            series: [{ name: 'Objectives', data: pieData }]
        });
    }

    function initStatusChart() {
        var total = parseInt($('#kpiTotal').text()) || 0;
        var completed = parseInt($('#kpiCompleted').text()) || 0;
        var onTrack = parseInt($('#kpiOnTrack').text()) || 0;
        var atRisk = parseInt($('#kpiAtRisk').text()) || 0;
        var overdue = parseInt($('#kpiOverdue').text()) || 0;

        if (total === 0) {
            $('#chartStatus').html('<div class="text-center text-muted py-5"><i class="fas fa-chart-bar fa-3x mb-3 d-block"></i>No data available</div>');
            return;
        }

        statusChart = Highcharts.chart('chartStatus', {
            chart: { type: 'bar', height: 260 },
            title: { text: '' },
            credits: { enabled: false },
            xAxis: { categories: [app.localize('Completed'), app.localize('OnTrack'), app.localize('AtRisk'), app.localize('Overdue')] },
            yAxis: { min: 0, title: { text: '' }, allowDecimals: false },
            plotOptions: { bar: { colorByPoint: true, dataLabels: { enabled: true, style: { fontSize: '12px', color: '#fff' } } } },
            colors: ['#28a745', '#17a2b8', '#ffc107', '#dc3545'],
            legend: { enabled: false },
            series: [{ name: 'Count', data: [completed, onTrack, atRisk, overdue] }]
        });
    }

    // Filter and render report - Auto loads Objectives
    function filterAndRenderReport() {
        debugger;
        var fromDate = getDateFilter($('#fromDatePicker'));
        var toDate = getDateFilter($('#toDatePicker'));

        // Filter for Objectives only (and their KeyResults as children)
        var filteredData = filterObjectivesWithKeyResults(originalHierarchyData, fromDate, toDate);
        console.log('Filtered objectives:', filteredData.length, 'items');

        if (filteredData.length === 0) {
            $('#reportContent').html('<div class="text-center text-muted py-4"><i class="fas fa-inbox fa-3x mb-3 d-block text-secondary"></i><p class="h6">' + app.localize('NoObjectivesFound') + '</p><p class="small text-muted">Try adjusting the date range</p></div>');
            updateKPIs({ total: 0, completed: 0, onTrack: 0, atRisk: 0, overdue: 0, avgProgress: 0 });
            return;
        }

        // Calculate stats and update KPIs
        var stats = calculateStats(filteredData);
        updateKPIs(stats);

        // Update header info from first item
        updateReportHeader(filteredData);

        // Render report content
        var html = renderReportContent(filteredData);
        $('#reportContent').html(html);

        // Update selection count
        updateSelectButtonText();

        // Update charts
        updateStatusChart(stats);
    }

    // Filter to get only Objectives with their KeyResults
    function filterObjectivesWithKeyResults(nodes, fromDate, toDate) {
        if (!nodes || nodes.length === 0) return [];

        var result = [];

        function traverse(items) {
            for (var i = 0; i < items.length; i++) {
                var node = items[i];
                var nodeType = getProp(node, 'Type') || '';
                var children = getProp(node, 'SubStrategy') || [];

                // If this is an Objective, include it with its KeyResults
                if (nodeType === 'Objective') {
                    if (passesDateFilter(node, fromDate, toDate)) {
                        var nodeCopy = JSON.parse(JSON.stringify(node));
                        // Filter children to only include KeyResults
                        var keyResults = [];
                        var nodeChildren = getProp(nodeCopy, 'SubStrategy') || [];
                        for (var j = 0; j < nodeChildren.length; j++) {
                            var child = nodeChildren[j];
                            if (getProp(child, 'Type') === 'KeyResult') {
                                keyResults.push(child);
                            }
                        }
                        // Set filtered children
                        if (nodeCopy.subStrategy !== undefined) {
                            nodeCopy.subStrategy = keyResults;
                        } else {
                            nodeCopy.SubStrategy = keyResults;
                        }
                        result.push(nodeCopy);
                    }
                }

                // Continue traversing children
                if (children.length > 0) {
                    traverse(children);
                }
            }
        }

        traverse(nodes);
        return result;
    }

    function passesDateFilter(node, fromDate, toDate) {
        if (!fromDate && !toDate) return true;
        var nodeFromDate = getProp(node, 'FromDate') ? new Date(getProp(node, 'FromDate')) : null;
        var nodeToDate = getProp(node, 'ToDate') ? new Date(getProp(node, 'ToDate')) : null;

        if (fromDate && nodeToDate && nodeToDate < fromDate) return false;
        if (toDate && nodeFromDate && nodeFromDate > toDate) return false;
        return true;
    }

    // Calculate stats
    function calculateStats(nodes) {
        var stats = { total: 0, completed: 0, onTrack: 0, atRisk: 0, overdue: 0, progressSum: 0 };

        for (var i = 0; i < nodes.length; i++) {
            var node = nodes[i];
            stats.total++;

            var progress = getProp(node, 'Progress') || 0;
            var toDate = getProp(node, 'ToDate');

            stats.progressSum += progress;

            if (progress >= 100) {
                stats.completed++;
            } else if (toDate && new Date(toDate) < new Date()) {
                stats.overdue++;
            } else if (progress > 0) {
                stats.onTrack++;
            } else {
                stats.atRisk++;
            }

            // Count KeyResults
            var children = getProp(node, 'SubStrategy') || [];
            for (var j = 0; j < children.length; j++) {
                var kr = children[j];
                var krProgress = getProp(kr, 'Progress') || 0;
                var krToDate = getProp(kr, 'ToDate');

                stats.total++;
                stats.progressSum += krProgress;

                if (krProgress >= 100) {
                    stats.completed++;
                } else if (krToDate && new Date(krToDate) < new Date()) {
                    stats.overdue++;
                } else if (krProgress > 0) {
                    stats.onTrack++;
                } else {
                    stats.atRisk++;
                }
            }
        }

        stats.avgProgress = stats.total > 0 ? Math.round(stats.progressSum / stats.total) : 0;
        return stats;
    }

    // Update KPI cards
    function updateKPIs(stats) {
        $('#kpiTotal').text(stats.total);
        $('#kpiCompleted').text(stats.completed);
        $('#kpiOnTrack').text(stats.onTrack);
        $('#kpiAtRisk').text(stats.atRisk);
        $('#kpiOverdue').text(stats.overdue);
        $('#kpiAvgProgress').text(stats.avgProgress + '%');
    }

    // Update report header
    function updateReportHeader(items) {
        debugger;
        if (!items || items.length === 0) {
            $('#reportDepartment').text('-');
            $('#reportPeriod').text('-');
            $('#reportTargetDate').text('-');
            return;
        }

        // Get unique departments
        var departments = [];
        for (var i = 0; i < items.length; i++) {
            var dept = getProp(items[i], 'Department');
            if (dept && departments.indexOf(dept) === -1) {
                departments.push(dept);
            }
        }
        $('#reportDepartment').text(departments.length > 0 ? departments.join(', ') : '-');

        // Get date range from all items
        var minDate = null, maxDate = null;
        for (var i = 0; i < items.length; i++) {
            var fromDate = getProp(items[i], 'FromDate');
            var toDate = getProp(items[i], 'ToDate');
            if (fromDate) {
                var fd = new Date(fromDate);
                if (!minDate || fd < minDate) minDate = fd;
            }
            if (toDate) {
                var td = new Date(toDate);
                if (!maxDate || td > maxDate) maxDate = td;
            }
        }

        var period = '-';
        if (minDate || maxDate) {
            var from = minDate ? moment(minDate).format('MMM YYYY') : '';
            var to = maxDate ? moment(maxDate).format('MMM YYYY') : '';
            period = from + (from && to ? ' - ' : '') + to;
        }
        $('#reportPeriod').text(period);
        $('#reportTargetDate').text(maxDate ? moment(maxDate).format('DD-MMM-YYYY') : '-');
    }

    // Render report content
    function renderReportContent(items) {
        var html = '';
        debugger;
        for (var i = 0; i < items.length; i++) {
            var item = items[i];
            html += renderObjectiveSection(item, i + 1);
        }

        return html;
    }

    // Render single objective section with nested Key Results
    function renderObjectiveSection(item, index) {
        debugger;
        var objId = getProp(item, 'Id') || index;
        var description = getProp(item, 'Description') || 'Untitled';
        var department = getProp(item, 'Department') || '-';
        var responsibility = getProp(item, 'Responsibility') || '-';
        var fromDate = getProp(item, 'FromDate');
        var toDate = getProp(item, 'ToDate');
        var progress = getProp(item, 'Progress') || 0;
        var children = getProp(item, 'SubStrategy') || [];

        var period = formatPeriod(fromDate, toDate);

        var html = '';

        // Objective Card Container
        html += '<div class="objective-card" data-objective-id="' + objId + '">';

        // Objective Header (Navy Blue) with checkbox for selection
        html += '<div class="objective-header">';
        html += '<label class="objective-select-label no-print" style="margin-right: 10px; cursor: pointer;">';
        html += '<input type="checkbox" class="objective-checkbox" data-id="' + objId + '" checked style="width: 16px; height: 16px; cursor: pointer;">';
        html += '</label>';
        html += '<i class="fas fa-bullseye"></i>' + app.localize('Objective') + ' ' + index;
        html += '</div>';

        // Objective Body
        html += '<div class="objective-body">';

        // Objective Title first (prominent)
        html += '<div class="objective-title">' + description + '</div>';

        // Meta info row (Department, Responsibility, Period, Progress)
        html += '<div class="objective-meta">';
        html += '<div class="objective-meta-item"><i class="fas fa-building"></i><strong>' + department + '</strong></div>';
        html += '<div class="objective-meta-item"><i class="fas fa-user"></i>' + responsibility + '</div>';
        html += '<div class="objective-meta-item"><i class="fas fa-calendar-alt"></i>' + period + '</div>';
        html += '<div class="objective-meta-item"><i class="fas fa-chart-line"></i>' + progress + '%</div>';
        html += '</div>';

        // Key Results Section - NESTED inside Objective
        if (children.length > 0) {
            html += '<div class="kr-section">';
            html += '<div class="kr-section-header"><i class="fas fa-key"></i>' + app.localize('KeyResults') + ' (' + children.length + ')</div>';
            html += '<div class="kr-section-body">';
            html += '<div class="kr-list">';

            for (var j = 0; j < children.length; j++) {
                var kr = children[j];
                var krDesc = getProp(kr, 'Description') || 'Untitled';
                var krProgress = getProp(kr, 'Progress') || 0;
                var krTarget = getProp(kr, 'TargetValue') || '';
                var krStart = getProp(kr, 'StartValue') || '0';
                var krResponsibility = getProp(kr, 'Responsibility') || '-';
                var krResultType = getProp(kr, 'ResultType') || getProp(kr, 'Metric') || 0;
                var krResultTypeName = getProp(kr, 'ResultTypeName') || getProp(kr, 'MetricName') || '';
                var krToDate = getProp(kr, 'ToDate');

                // Get metric symbol
                var metric = getMetricSymbol(krResultType, krResultTypeName);

                // Format values with metric
                var startDisplay = formatValueWithMetric(krStart, metric, krResultType);
                var targetDisplay = formatValueWithMetric(krTarget, metric, krResultType);

                // Determine progress bar color class
                var progressClass = '';
                if (krProgress >= 100) {
                    progressClass = 'completed';
                } else if (krToDate && new Date(krToDate) < new Date()) {
                    progressClass = 'overdue';
                } else if (krProgress < 30) {
                    progressClass = 'at-risk';
                }

                html += '<div class="key-result-item">';
                html += '<div class="kr-number">' + (j + 1) + '</div>';
                html += '<div class="kr-content">';
                html += '<div class="kr-title">' + krDesc + '</div>';

                // Key Result details (Start → Target with Metric, Responsibility)
                html += '<div class="kr-details">';
                html += '<div class="kr-detail-item"><i class="fas fa-play-circle"></i><span>' + app.localize('Start') + ': <strong>' + startDisplay + '</strong></span></div>';
                if (krTarget) {
                    html += '<div class="kr-detail-item"><i class="fas fa-bullseye"></i><span>' + app.localize('Target') + ': <strong>' + targetDisplay + '</strong></span></div>';
                }
                if (metric) {
                    html += '<div class="kr-detail-item"><i class="fas fa-ruler"></i><span>' + app.localize('Metric') + ': <strong>' + metric + '</strong></span></div>';
                }
                html += '<div class="kr-detail-item"><i class="fas fa-user"></i><span>' + krResponsibility + '</span></div>';
                html += '</div>';

                // Progress bar
                html += '<div class="kr-progress-row">';
                html += '<div class="kr-progress-bar"><div class="kr-progress-fill ' + progressClass + '" style="width: ' + krProgress + '%;"></div></div>';
                html += '<div class="kr-progress-text">' + krProgress + '%</div>';
                html += '</div>';

                html += '</div>'; // End kr-content
                html += '</div>'; // End key-result-item
            }

            html += '</div>'; // End kr-list
            html += '</div>'; // End kr-section-body
            html += '</div>'; // End kr-section
        }

        html += '</div>'; // End objective-body
        html += '</div>'; // End objective-card

        return html;
    }

    function formatPeriod(fromDate, toDate) {
        if (!fromDate && !toDate) return '-';
        var from = fromDate ? moment(fromDate).format('MMM YYYY') : '';
        var to = toDate ? moment(toDate).format('MMM YYYY') : '';
        return from + (from && to ? ' - ' : '') + to;
    }

    // Get metric symbol based on ResultType
    function getMetricSymbol(resultType, customName) {
        if (!resultType) return '';
        switch (resultType) {
            case 1: return '%';
            case 2: return '$';
            case 3: return '€';
            case 4: return '£';
            case 5: return '¥';
            case 6: return 'USD';
            case 7: return 'EUR';
            case 8: return 'GBP';
            case 9: return 'dollars';
            case 10: return 'euros';
            case 11: return 'pounds';
            case 12: return 'answers';
            case 13: return 'articles';
            case 14: return 'clients';
            case 15: return 'items';
            case 16: return 'meetings';
            case 17: return 'NPS';
            case 18: return 'people';
            case 19: return 'persons';
            case 20: return 'posts';
            case 21: return 'projects';
            case 22: return 'signups';
            case 23: return 'trials';
            case 24: return 'visitors';
            case 25: return customName || '';
            default: return '';
        }
    }

    // Format value with metric symbol (prefix for currency, suffix for units)
    function formatValueWithMetric(value, metric, resultType) {
        if (!value && value !== 0) return '-';
        if (!metric) return value;

        // Currency symbols go before the value
        var prefixSymbols = ['$', '€', '£', '¥'];
        if (prefixSymbols.indexOf(metric) !== -1) {
            return metric + ' ' + value;
        }

        // Percentage goes after with no space
        if (resultType === 1 || metric === '%') {
            return value + '%';
        }

        // Currency codes and units go after with space
        return value + ' ' + metric;
    }

    // Update status chart
    function updateStatusChart(stats) {
        if (statusChart) {
            statusChart.series[0].setData([stats.completed, stats.onTrack, stats.atRisk, stats.overdue], true);
        }
    }

    // Download PDF - Server-side (primary) with frontend backup
    function downloadPdf() {
        var fromDate = getDateFilter($('#fromDatePicker'));
        var toDate = getDateFilter($('#toDatePicker'));

        // Get selected objective IDs
        var selectedIds = [];
        $('.objective-checkbox:checked').each(function() {
            selectedIds.push($(this).data('id'));
        });

        if (selectedIds.length === 0) {
            abp.notify.warn(app.localize('PleaseSelectAtLeastOneObjective'));
            return;
        }

        // Get filtered objectives
        var filteredData = filterObjectivesWithKeyResults(originalHierarchyData, fromDate, toDate);

        // Filter to only include selected objectives
        filteredData = filteredData.filter(function(obj) {
            var objId = getProp(obj, 'Id');
            return selectedIds.indexOf(objId) !== -1;
        });

        if (filteredData.length === 0) {
            abp.notify.warn(app.localize('NoObjectivesFound'));
            return;
        }

        // Transform data for server-side PDF generation
        var objectives = filteredData.map(function(obj) {
            var keyResults = (getProp(obj, 'SubStrategy') || []).map(function(kr) {
                var krResultType = getProp(kr, 'ResultType') || getProp(kr, 'Metric') || 0;
                var krResultTypeName = getProp(kr, 'ResultTypeName') || getProp(kr, 'MetricName') || '';
                return {
                    id: getProp(kr, 'Id') || 0,
                    description: getProp(kr, 'Description') || '',
                    startValue: (getProp(kr, 'StartValue') || '0').toString(),
                    targetValue: (getProp(kr, 'TargetValue') || '').toString(),
                    actualValue: (getProp(kr, 'ActualValue') || getProp(kr, 'CurrentValue') || '').toString(),
                    metric: getMetricSymbol(krResultType, krResultTypeName),
                    responsibility: getProp(kr, 'Responsibility') || '-',
                    progress: getProp(kr, 'Progress') || 0,
                    toDate: getProp(kr, 'ToDate') || null
                };
            });

            return {
                id: getProp(obj, 'Id') || 0,
                description: getProp(obj, 'Description') || 'Untitled',
                department: getProp(obj, 'Department') || '-',
                responsibility: getProp(obj, 'Responsibility') || '-',
                fromDate: getProp(obj, 'FromDate') || null,
                toDate: getProp(obj, 'ToDate') || null,
                progress: getProp(obj, 'Progress') || 0,
                keyResults: keyResults
            };
        });

        var input = {
            objectives: objectives,
            fromDate: fromDate ? moment(fromDate).format('DD-MMM-YYYY') : null,
            toDate: toDate ? moment(toDate).format('DD-MMM-YYYY') : null
        };

        // Show loading
        abp.ui.setBusy();

        // Server-side PDF generation
        $.ajax({
            url: abp.appPath + 'App/Objectives/ExportComprehensiveReportPdf',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify(input),
            xhrFields: {
                responseType: 'blob'
            },
            success: function(data) {
                abp.ui.clearBusy();
                // Create download link
                var blob = new Blob([data], { type: 'application/pdf' });
                var link = document.createElement('a');
                link.href = window.URL.createObjectURL(blob);
                link.download = 'Objectives_Report_' + moment().format('YYYY-MM-DD') + '.pdf';
                link.click();
                window.URL.revokeObjectURL(link.href);
                abp.notify.success(app.localize('PdfDownloadedSuccessfully'));
            },
            error: function(xhr, status, error) {
                console.error('Server PDF failed, falling back to client-side:', error);
                abp.ui.clearBusy();
                // Fallback to client-side PDF generation
                downloadPdfClientSide();
            }
        });
    }

    // Backup: Client-side PDF generation using html2pdf.js
    function downloadPdfClientSide() {
        var logoUrl = $('#companyLogoUrl').val() || '';
        var reportTitle = app.localize('ObjectivesComprehensiveReport');
        var reportDate = moment().format('DD-MMM-YYYY');
        debugger;
        // Clone the report container
        var reportContent = document.getElementById('reportContainer').cloneNode(true);

        // Create PDF wrapper with header
        var pdfWrapper = document.createElement('div');
        pdfWrapper.id = 'pdfWrapper';
        pdfWrapper.style.cssText = 'background: #fff; padding: 0;';

        // PDF Header with Logo
        var headerHtml = '<div style="display: flex; justify-content: space-between; align-items: center; padding: 15px 20px; border-bottom: 3px solid #000080; margin-bottom: 20px;">';
        if (logoUrl) {
            headerHtml += '<div><img src="' + logoUrl + '" style="max-height: 60px; max-width: 180px;" alt="Company Logo" crossorigin="anonymous"></div>';
        } else {
            headerHtml += '<div></div>';
        }
        headerHtml += '<div style="text-align: right;">';
        headerHtml += '<h2 style="margin: 0; color: #000080; font-size: 18px;">' + reportTitle + '</h2>';
        headerHtml += '<p style="margin: 5px 0 0; color: #666; font-size: 12px;">' + app.localize('GeneratedOn') + ': ' + reportDate + '</p>';
        headerHtml += '</div>';
        headerHtml += '</div>';

        pdfWrapper.innerHTML = headerHtml;
        pdfWrapper.appendChild(reportContent);

        // Temporarily add to document (hidden)
        pdfWrapper.style.position = 'absolute';
        pdfWrapper.style.left = '-9999px';
        document.body.appendChild(pdfWrapper);

        var opt = {
            margin: [10, 10, 10, 10],
            filename: 'Objectives_Report_' + moment().format('YYYY-MM-DD') + '.pdf',
            image: { type: 'jpeg', quality: 0.98 },
            html2canvas: { scale: 2, useCORS: true, logging: false, allowTaint: true },
            jsPDF: { unit: 'mm', format: 'a4', orientation: 'portrait' },
            pagebreak: { mode: ['avoid-all', 'css', 'legacy'] }
        };

        // Show loading
        abp.ui.setBusy();

        html2pdf().set(opt).from(pdfWrapper).save().then(function() {
            // Remove temporary wrapper
            document.body.removeChild(pdfWrapper);
            abp.ui.clearBusy();
            abp.notify.success(app.localize('PdfDownloadedSuccessfully'));
        }).catch(function(err) {
            // Remove temporary wrapper on error
            if (document.body.contains(pdfWrapper)) {
                document.body.removeChild(pdfWrapper);
            }
            abp.ui.clearBusy();
            abp.notify.error(app.localize('ErrorDownloadingPdf'));
            console.error('PDF Error:', err);
        });
    }

    // Event Handlers
    function initEventHandlers() {
        debugger;
        $('#btnApplyFilter').on('click', function () {
            filterAndRenderReport();
        });

        $('#btnClearFilter').on('click', function () {
            $('#fromDatePicker').datetimepicker('clear');
            $('#toDatePicker').datetimepicker('clear');
            filterAndRenderReport();
        });

        $('#btnDownloadPdf').on('click', function () {
            downloadPdf();
        });

        // Select All / Deselect All objectives
        $('#btnSelectAll').on('click', function () {
            $('.objective-checkbox').prop('checked', true);
            updateSelectButtonText();
        });

        $('#btnDeselectAll').on('click', function () {
            $('.objective-checkbox').prop('checked', false);
            updateSelectButtonText();
        });

        // Toggle select all button text based on selection state
        $(document).on('change', '.objective-checkbox', function () {
            updateSelectButtonText();
        });
    }

    function updateSelectButtonText() {
        var total = $('.objective-checkbox').length;
        var checked = $('.objective-checkbox:checked').length;
        $('#selectedCount').text(checked + '/' + total);
    }

})();
