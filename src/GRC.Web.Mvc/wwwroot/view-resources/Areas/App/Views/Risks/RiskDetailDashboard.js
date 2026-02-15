/**
 * Single Risk Detail Dashboard
 * Features: Heat Map, Highcharts Gauges, Charts, Task List
 */

(function () {
    $(function () {
        var _dashboardService = {
            // Heat map is now rendered by RiskMatrixTool ViewComponent
            // No custom initialization needed

            initializeGauges: function () {
                var gaugeOptions = function(value, color) {
                    return {
                        chart: { type: 'solidgauge', height: 200 },
                        title: null, credits: { enabled: false },
                        pane: { center: ['50%', '70%'], size: '120%', startAngle: -90, endAngle: 90,
                            background: { backgroundColor: '#f0f0f0', innerRadius: '70%', outerRadius: '100%', shape: 'arc', borderWidth: 0 }
                        },
                        tooltip: { enabled: false },
                        yAxis: { min: 0, max: 100, lineWidth: 0, tickWidth: 0, minorTickInterval: null, labels: { enabled: false }, stops: [[1, color]] },
                        plotOptions: { solidgauge: { innerRadius: '70%', rounded: true,
                            dataLabels: { y: -25, borderWidth: 0, useHTML: true, format: '<div style="text-align:center"><span style="font-size:28px">{y}%</span></div>' }
                        } },
                        series: [{ name: 'Value', data: [value], color: color }]
                    };
                };

                // Control Effectiveness Gauge
                Highcharts.chart('gaugeControl', gaugeOptions(Math.round(dashboardData.controlEffectiveness), '#FFC107'));

                // Mitigation Progress Gauge
                Highcharts.chart('gaugeMitigation', gaugeOptions(Math.round(dashboardData.mitigationProgress), '#17A2B8'));

                // Risk Reduction Gauge
                Highcharts.chart('gaugeRiskReduction', gaugeOptions(Math.round(dashboardData.riskReduction), '#28A745'));
            },

            initializeCharts: function () {
                // Risk Progression Line Chart
                Highcharts.chart('chartRiskProgression', {
                    chart: { type: 'spline', height: 350 },
                    title: { text: '' },
                    credits: { enabled: false },
                    xAxis: { categories: dashboardData.riskProgression.Categories || [] },
                    yAxis: { title: { text: 'Risk Score' } },
                    tooltip: {
                        formatter: function () {
                            var idx = this.point.index;
                            var likelihood = dashboardData.riskProgression.LikelihoodValues ? dashboardData.riskProgression.LikelihoodValues[idx] : 'N/A';
                            var consequence = dashboardData.riskProgression.ConsequenceValues ? dashboardData.riskProgression.ConsequenceValues[idx] : 'N/A';
                            return this.y + ' (L' + likelihood + ' × C' + consequence + ')';
                        }
                    },
                    series: [{ name: 'Risk Score', data: dashboardData.riskProgression.ScoreValues || [], color: '#007BFF', marker: { radius: 6 } }]
                });

                // Tasks Breakdown Donut Chart
                Highcharts.chart('chartTasksBreakdown', {
                    chart: { type: 'pie', options3d: { enabled: true, alpha: 45, beta: 0 }, height: 200 },
                    title: { text: '' },
                    credits: { enabled: false },
                    plotOptions: { pie: { innerSize: '50%', depth: 45, allowPointSelect: true, cursor: 'pointer', dataLabels: { enabled: true, format: '{point.name}: {point.y}' }, showInLegend: true } },
                    legend: { layout: 'horizontal', align: 'center', verticalAlign: 'bottom' },
                    series: [{ name: 'Tasks', data: [
                        { name: 'Completed', y: dashboardData.tasksBreakdown.Completed || 0, color: '#28A745' },
                        { name: 'In Progress', y: dashboardData.tasksBreakdown.InProgress || 0, color: '#007BFF' },
                        { name: 'Pending', y: dashboardData.tasksBreakdown.Pending || 0, color: '#FFC107' },
                        { name: 'Overdue', y: dashboardData.tasksBreakdown.Overdue || 0, color: '#DC3545' }
                    ] }]
                });
            },

            initializeThemeToggle: function () {
                // Load saved theme preference
                var savedTheme = localStorage.getItem('riskDashboardTheme') || 'light';
                if (savedTheme === 'dark') {
                    $('#AuditReportScroll').addClass('dark-mode');
                    $('#themeIcon').removeClass('fa-moon').addClass('fa-sun');
                    $('#themeText').text('Light Mode');
                }

                // Theme toggle button click handler
                $('#btnThemeToggle').on('click', function () {
                    var modalBody = $('#AuditReportScroll');
                    var themeIcon = $('#themeIcon');
                    var themeText = $('#themeText');

                    if (modalBody.hasClass('dark-mode')) {
                        // Switch to Light Mode
                        modalBody.removeClass('dark-mode');
                        themeIcon.removeClass('fa-sun').addClass('fa-moon');
                        themeText.text('Dark Mode');
                        localStorage.setItem('riskDashboardTheme', 'light');
                    } else {
                        // Switch to Dark Mode
                        modalBody.addClass('dark-mode');
                        themeIcon.removeClass('fa-moon').addClass('fa-sun');
                        themeText.text('Light Mode');
                        localStorage.setItem('riskDashboardTheme', 'dark');
                    }
                });
            },

            initializeExportPrint: function () {
                // Export to PDF functionality
                $('#btnExportPDF').on('click', function () {
                    // Use browser print dialog with PDF option
                    var printContents = $('.card-custom').clone();
                    printContents.find('.btn').remove(); // Remove buttons from print

                    var printWindow = window.open('', '', 'height=800,width=1200');
                    printWindow.document.write('<html><head><title>Risk Detail Dashboard</title>');
                    printWindow.document.write('<style>');
                    printWindow.document.write('body { font-family: Arial, sans-serif; }');
                    printWindow.document.write('.kpi-card { border: 1px solid #ddd; padding: 15px; margin: 10px; display: inline-block; border-radius: 8px; }');
                    printWindow.document.write('.kpi-value { font-size: 2rem; font-weight: bold; }');
                    printWindow.document.write('.kpi-label { font-size: 0.9rem; color: #666; }');
                    printWindow.document.write('.heat-map-table { border-collapse: collapse; margin: 20px auto; }');
                    printWindow.document.write('.heat-map-table td { border: 1px solid #ddd; padding: 10px; text-align: center; }');
                    printWindow.document.write('.task-list-item { border-bottom: 1px solid #eee; padding: 10px; }');
                    printWindow.document.write('h4, h5, h6 { color: #333; margin-top: 20px; }');
                    printWindow.document.write('</style>');
                    printWindow.document.write('</head><body>');
                    printWindow.document.write(printContents.html());
                    printWindow.document.write('</body></html>');
                    printWindow.document.close();

                    setTimeout(function () {
                        printWindow.print();
                        printWindow.close();
                    }, 500);
                });

                // Print functionality
                $('#btnPrint').on('click', function () {
                    window.print();
                });
            },

            init: function () {
                // Initialize all dashboard components
                // Heat map is rendered server-side by RiskMatrixTool ViewComponent
                this.initializeGauges();
                this.initializeCharts();
                this.initializeThemeToggle();
                this.initializeExportPrint();
            }
        };

        // Initialize dashboard on page load
        _dashboardService.init();
    });
})();
