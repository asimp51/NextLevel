ï»¿(function ($) {
    app.modals.ViewDashboard = function () {
        var _modalManager;
        debugger
        var chartInstances = {
            gaugeControl: null,
            gaugeMitigation: null,
            gaugeRiskReduction: null,
            chartProgression: null,
            chartTasks: null
        };

        // Helper function to destroy chart instances safely
        function destroyChartInstance(chartName) {
            if (chartInstances[chartName]) {
                try {
                    chartInstances[chartName].destroy();
                    chartInstances[chartName] = null;
                } catch (e) {
                    console.warn('Error destroying chart ' + chartName + ':', e);
                }
            }
        }

        // Cleanup function to call when modal is closed
        function cleanupCharts() {
            destroyChartInstance('gaugeControl');
            destroyChartInstance('gaugeMitigation');
            destroyChartInstance('gaugeRiskReduction');
            destroyChartInstance('chartProgression');
            destroyChartInstance('chartTasks');
        }

        function initializeGauges() {
            // Check if elements exist before creating charts
            if (!document.querySelector("#gaugeControl") ||
                !document.querySelector("#gaugeMitigation") ||
                !document.querySelector("#gaugeRiskReduction")) {
                console.warn('Gauge elements not found in DOM');
                return;
            }

            // Check if dashboardData exists
            if (typeof dashboardData === 'undefined') {
                console.error('dashboardData is not defined');
                return;
            }

            // Destroy existing chart instances if any
            destroyChartInstance('gaugeControl');
            destroyChartInstance('gaugeMitigation');
            destroyChartInstance('gaugeRiskReduction');

            // Completely clear the containers - remove all children and attributes
            var gaugeControlEl = document.querySelector("#gaugeControl");
            var gaugeMitigationEl = document.querySelector("#gaugeMitigation");
            var gaugeRiskReductionEl = document.querySelector("#gaugeRiskReduction");

            if (gaugeControlEl) {
                gaugeControlEl.innerHTML = '';
                gaugeControlEl.removeAttribute('class');
                gaugeControlEl.removeAttribute('style');
            }
            if (gaugeMitigationEl) {
                gaugeMitigationEl.innerHTML = '';
                gaugeMitigationEl.removeAttribute('class');
                gaugeMitigationEl.removeAttribute('style');
            }
            if (gaugeRiskReductionEl) {
                gaugeRiskReductionEl.innerHTML = '';
                gaugeRiskReductionEl.removeAttribute('class');
                gaugeRiskReductionEl.removeAttribute('style');
            }

            try {
                // Debug: Check the data values
                console.log('Dashboard Data:', dashboardData);
                console.log('Control Effectiveness:', dashboardData.controlEffectiveness);
                console.log('Mitigation Progress:', dashboardData.mitigationProgress);
                console.log('Risk Reduction:', dashboardData.riskReduction);

                // Ensure values are valid numbers between 0-100
                var controlValue = Math.max(0, Math.min(100, Math.round(dashboardData.controlEffectiveness || 0)));
                var mitigationValue = Math.max(0, Math.min(100, Math.round(dashboardData.mitigationProgress || 0)));
                var riskReductionValue = Math.max(0, Math.min(100, Math.round(dashboardData.riskReduction || 0)));

                console.log('Rounded Control Value:', controlValue);
                console.log('Rounded Mitigation Value:', mitigationValue);
                console.log('Rounded Risk Reduction Value:', riskReductionValue);

                // Control Effectiveness Gauge
                var optionsControl = {
                    series: [controlValue],
                    chart: {
                        type: 'radialBar',
                        height: 200,
                        width: '100%',
                        sparkline: {
                            enabled: false
                        }
                    },
                    plotOptions: {
                        radialBar: {
                            hollow: {
                                size: '60%',
                            },
                            dataLabels: {
                                name: {
                                    show: false
                                },
                                value: {
                                    fontSize: '28px',
                                    formatter: function (val) {
                                        return val + '%';
                                    }
                                }
                            }
                        },
                    },
                    colors: ['#FFC107'],
                };
                chartInstances.gaugeControl = new ApexCharts(document.querySelector("#gaugeControl"), optionsControl);
                chartInstances.gaugeControl.render();

                // Mitigation Progress Gauge
                var optionsMitigation = {
                    series: [mitigationValue],
                    chart: {
                        type: 'radialBar',
                        height: 200,
                        width: '100%',
                        sparkline: {
                            enabled: false
                        }
                    },
                    plotOptions: {
                        radialBar: {
                            hollow: {
                                size: '60%',
                            },
                            dataLabels: {
                                name: {
                                    show: false
                                },
                                value: {
                                    fontSize: '28px',
                                    formatter: function (val) {
                                        return val + '%';
                                    }
                                }
                            }
                        },
                    },
                    colors: ['#17A2B8'],
                };
                chartInstances.gaugeMitigation = new ApexCharts(document.querySelector("#gaugeMitigation"), optionsMitigation);
                chartInstances.gaugeMitigation.render();

                // Risk Reduction Gauge
                var optionsRiskReduction = {
                    series: [riskReductionValue],
                    chart: {
                        type: 'radialBar',
                        height: 200,
                        width: '100%',
                        sparkline: {
                            enabled: false
                        }
                    },
                    plotOptions: {
                        radialBar: {
                            hollow: {
                                size: '60%',
                            },
                            dataLabels: {
                                name: {
                                    show: false
                                },
                                value: {
                                    fontSize: '28px',
                                    formatter: function (val) {
                                        return val + '%';
                                    }
                                }
                            }
                        },
                    },
                    colors: ['#28A745'],
                };
                chartInstances.gaugeRiskReduction = new ApexCharts(document.querySelector("#gaugeRiskReduction"), optionsRiskReduction);
                chartInstances.gaugeRiskReduction.render();
            } catch (e) {
                console.error('Error initializing gauges:', e);
            }
        }

        function initializeCharts() {
            // Check if elements exist before creating charts
            if (!document.querySelector("#chartRiskProgression") ||
                !document.querySelector("#chartTasksBreakdown")) {
                console.warn('Chart elements not found in DOM');
                return;
            }

            // Check if dashboardData exists
            if (typeof dashboardData === 'undefined') {
                console.error('dashboardData is not defined');
                return;
            }

            // Destroy existing chart instances if any
            destroyChartInstance('chartProgression');
            destroyChartInstance('chartTasks');

            // Completely clear the containers
            var chartProgressionEl = document.querySelector("#chartRiskProgression");
            var chartTasksEl = document.querySelector("#chartTasksBreakdown");

            if (chartProgressionEl) {
                chartProgressionEl.innerHTML = '';
                chartProgressionEl.removeAttribute('class');
                chartProgressionEl.removeAttribute('style');
            }
            if (chartTasksEl) {
                chartTasksEl.innerHTML = '';
                chartTasksEl.removeAttribute('class');
                chartTasksEl.removeAttribute('style');
            }

            try {
                // Risk Progression Line Chart
                var optionsProgression = {
                    series: [{
                        name: 'Risk Score',
                        data: dashboardData.riskProgression.ScoreValues || []
                    }],
                    chart: {
                        height: 350,
                        type: 'line',
                        toolbar: {
                            show: true
                        }
                    },
                    stroke: {
                        width: 3,
                        curve: 'smooth'
                    },
                    xaxis: {
                        categories: dashboardData.riskProgression.Categories || [],
                    },
                    colors: ['#007BFF'],
                    markers: {
                        size: 6,
                        colors: ['#007BFF', '#FFC107', '#28A745'],
                        strokeColors: '#fff',
                        strokeWidth: 2,
                        hover: {
                            size: 8
                        }
                    },
                    yaxis: {
                        title: {
                            text: 'Risk Score'
                        }
                    },
                    tooltip: {
                        y: {
                            formatter: function (val, { seriesIndex, dataPointIndex, w }) {
                                var likelihood = dashboardData.riskProgression.LikelihoodValues[dataPointIndex];
                                var consequence = dashboardData.riskProgression.ConsequenceValues[dataPointIndex];
                                return val + ' (L' + likelihood + ' Ã— C' + consequence + ')';
                            }
                        }
                    }
                };
                chartInstances.chartProgression = new ApexCharts(document.querySelector("#chartRiskProgression"), optionsProgression);
                chartInstances.chartProgression.render();

                // Tasks Breakdown Donut Chart
                var optionsTasks = {
                    series: [
                        dashboardData.tasksBreakdown.Completed || 0,
                        dashboardData.tasksBreakdown.InProgress || 0,
                        dashboardData.tasksBreakdown.Pending || 0,
                        dashboardData.tasksBreakdown.Overdue || 0
                    ],
                    chart: {
                        type: 'donut',
                        height: 350
                    },
                    labels: ['Completed', 'In Progress', 'Pending', 'Overdue'],
                    colors: ['#28A745', '#007BFF', '#FFC107', '#DC3545'],
                    legend: {
                        position: 'bottom'
                    },
                    plotOptions: {
                        pie: {
                            donut: {
                                size: '70%'
                            }
                        }
                    },
                    responsive: [{
                        breakpoint: 480,
                        options: {
                            chart: {
                                width: 300
                            },
                            legend: {
                                position: 'bottom'
                            }
                        }
                    }]
                };
                chartInstances.chartTasks = new ApexCharts(document.querySelector("#chartTasksBreakdown"), optionsTasks);
                chartInstances.chartTasks.render();
            } catch (e) {
                console.error('Error initializing charts:', e);
            }
        }

        function initializeExportPrint() {
            // Use event delegation for dynamic elements
            $(document).off('click', '#btnExportPDF').on('click', '#btnExportPDF', function () {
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
            $(document).off('click', '#btnPrint').on('click', '#btnPrint', function () {
                window.print();
            });
        }

        // Retry initialization with delay
        function initializeWithRetry() {
            var retryCount = 0;
            var maxRetries = 5;

            function tryInitialize() {
                if (retryCount >= maxRetries) {
                    console.error('Failed to initialize charts after ' + maxRetries + ' attempts');
                    return;
                }

                // Check if required elements and data are available
                if (typeof dashboardData === 'undefined' ||
                    !document.querySelector("#gaugeControl") ||
                    !document.querySelector("#chartRiskProgression")) {
                    console.log('Retrying chart initialization... attempt ' + (retryCount + 1));
                    retryCount++;
                    setTimeout(tryInitialize, 300);
                    return;
                }

                // If we have everything, initialize charts
                initializeGauges();
                initializeCharts();
                initializeExportPrint();
            }

            tryInitialize();
        }

        this.init = function (modalManager) {
            _modalManager = modalManager;
            var modal = _modalManager.getModal();

            // Cleanup when modal closes
            modal.on('hidden.bs.modal', function () {
                cleanupCharts();
            });

            // Initialize charts with retry mechanism
            setTimeout(function () {
                initializeWithRetry();
            }, 100);
        };

        // Cleanup method that can be called externally
        this.cleanup = function () {
            cleanupCharts();
        };
    };
})(jQuery);