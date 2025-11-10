ï»¿(function ($) {
    app.modals.ViewDashboard = function () {
        var _modalManager;
        var chartInstances = {};

        this.init = function (modalManager) {
            _modalManager = modalManager;
            var modal = _modalManager.getModal();

            // Initialize chart instances object
            chartInstances = {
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
                    return false;
                }

                // Check if dashboardData exists
                if (typeof dashboardData === 'undefined') {
                    console.error('dashboardData is not defined');
                    return false;
                }

                // Destroy existing chart instances if any
                destroyChartInstance('gaugeControl');
                destroyChartInstance('gaugeMitigation');
                destroyChartInstance('gaugeRiskReduction');

                try {
                    // Ensure values are valid numbers between 0-100
                    var controlValue = Math.max(0, Math.min(100, Math.round(dashboardData.controlEffectiveness || 0)));
                    var mitigationValue = Math.max(0, Math.min(100, Math.round(dashboardData.mitigationProgress || 0)));
                    var riskReductionValue = Math.max(0, Math.min(100, Math.round(dashboardData.riskReduction || 0)));

                    // Control Effectiveness Gauge
                    var optionsControl = {
                        series: [controlValue],
                        chart: {
                            type: 'radialBar',
                            height: 200,
                            width: '100%',
                            animations: {
                                enabled: false // Disable animations to prevent rendering issues
                            }
                        },
                        plotOptions: {
                            radialBar: {
                                hollow: {
                                    size: '60%',
                                },
                                track: {
                                    background: '#f2f2f2'
                                },
                                dataLabels: {
                                    name: {
                                        show: false
                                    },
                                    value: {
                                        fontSize: '28px',
                                        fontWeight: 'bold',
                                        formatter: function (val) {
                                            return val + '%';
                                        },
                                        offsetY: 0
                                    }
                                }
                            },
                        },
                        colors: ['#FFC107'],
                    };

                    // Ensure the container is completely clean
                    var gaugeControlEl = document.querySelector("#gaugeControl");
                    gaugeControlEl.innerHTML = '';

                    chartInstances.gaugeControl = new ApexCharts(gaugeControlEl, optionsControl);
                    chartInstances.gaugeControl.render();

                    // Mitigation Progress Gauge
                    var optionsMitigation = {
                        series: [mitigationValue],
                        chart: {
                            type: 'radialBar',
                            height: 200,
                            width: '100%',
                            animations: {
                                enabled: false
                            }
                        },
                        plotOptions: {
                            radialBar: {
                                hollow: {
                                    size: '60%',
                                },
                                track: {
                                    background: '#f2f2f2'
                                },
                                dataLabels: {
                                    name: {
                                        show: false
                                    },
                                    value: {
                                        fontSize: '28px',
                                        fontWeight: 'bold',
                                        formatter: function (val) {
                                            return val + '%';
                                        },
                                        offsetY: 0
                                    }
                                }
                            },
                        },
                        colors: ['#17A2B8'],
                    };

                    var gaugeMitigationEl = document.querySelector("#gaugeMitigation");
                    gaugeMitigationEl.innerHTML = '';

                    chartInstances.gaugeMitigation = new ApexCharts(gaugeMitigationEl, optionsMitigation);
                    chartInstances.gaugeMitigation.render();

                    // Risk Reduction Gauge
                    var optionsRiskReduction = {
                        series: [riskReductionValue],
                        chart: {
                            type: 'radialBar',
                            height: 200,
                            width: '100%',
                            animations: {
                                enabled: false
                            }
                        },
                        plotOptions: {
                            radialBar: {
                                hollow: {
                                    size: '60%',
                                },
                                track: {
                                    background: '#f2f2f2'
                                },
                                dataLabels: {
                                    name: {
                                        show: false
                                    },
                                    value: {
                                        fontSize: '28px',
                                        fontWeight: 'bold',
                                        formatter: function (val) {
                                            return val + '%';
                                        },
                                        offsetY: 0
                                    }
                                }
                            },
                        },
                        colors: ['#28A745'],
                    };

                    var gaugeRiskReductionEl = document.querySelector("#gaugeRiskReduction");
                    gaugeRiskReductionEl.innerHTML = '';

                    chartInstances.gaugeRiskReduction = new ApexCharts(gaugeRiskReductionEl, optionsRiskReduction);
                    chartInstances.gaugeRiskReduction.render();

                    return true;
                } catch (e) {
                    console.error('Error initializing gauges:', e);
                    return false;
                }
            }

            function initializeCharts() {
                // Check if elements exist before creating charts
                if (!document.querySelector("#chartRiskProgression") ||
                    !document.querySelector("#chartTasksBreakdown")) {
                    console.warn('Chart elements not found in DOM');
                    return false;
                }

                // Check if dashboardData exists
                if (typeof dashboardData === 'undefined') {
                    console.error('dashboardData is not defined');
                    return false;
                }

                // Destroy existing chart instances if any
                destroyChartInstance('chartProgression');
                destroyChartInstance('chartTasks');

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
                            },
                            animations: {
                                enabled: false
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
                            colors: ['#007BFF'],
                            strokeColors: '#fff',
                            strokeWidth: 2,
                            hover: {
                                size: 8
                            }
                        },
                        yaxis: {
                            title: {
                                text: 'Risk Score'
                            },
                            min: 0
                        },
                        tooltip: {
                            y: {
                                formatter: function (val, { seriesIndex, dataPointIndex, w }) {
                                    var likelihood = dashboardData.riskProgression.LikelihoodValues ?
                                        dashboardData.riskProgression.LikelihoodValues[dataPointIndex] : 'N/A';
                                    var consequence = dashboardData.riskProgression.ConsequenceValues ?
                                        dashboardData.riskProgression.ConsequenceValues[dataPointIndex] : 'N/A';
                                    return val + ' (L' + likelihood + ' Ã— C' + consequence + ')';
                                }
                            }
                        }
                    };

                    var chartProgressionEl = document.querySelector("#chartRiskProgression");
                    chartProgressionEl.innerHTML = '';

                    chartInstances.chartProgression = new ApexCharts(chartProgressionEl, optionsProgression);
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
                            height: 350,
                            animations: {
                                enabled: false
                            }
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
                        }
                    };

                    var chartTasksEl = document.querySelector("#chartTasksBreakdown");
                    chartTasksEl.innerHTML = '';

                    chartInstances.chartTasks = new ApexCharts(chartTasksEl, optionsTasks);
                    chartInstances.chartTasks.render();

                    return true;
                } catch (e) {
                    console.error('Error initializing charts:', e);
                    return false;
                }
            }

            function initializeExportPrint() {
                // Use event delegation for dynamic elements
                $(document).off('click', '#btnExportPDF').on('click', '#btnExportPDF', function () {
                    // Your existing export code
                    var printContents = $('.card-custom').clone();
                    printContents.find('.btn').remove();

                    var printWindow = window.open('', '', 'height=800,width=1200');
                    printWindow.document.write('<html><head><title>Risk Detail Dashboard</title>');
                    printWindow.document.write('<style>');
                    printWindow.document.write('body { font-family: Arial, sans-serif; }');
                    printWindow.document.write('.kpi-card { border: 1px solid #ddd; padding: 15px; margin: 10px; display: inline-block; border-radius: 8px; }');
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

            // Cleanup when modal closes
            modal.on('hidden.bs.modal', function () {
                cleanupCharts();
            });

            // Use Bootstrap modal shown event for better timing
            modal.on('shown.bs.modal', function () {
                initializeWithRetry();
            });

            // Retry initialization with delay
            function initializeWithRetry() {
                var retryCount = 0;
                var maxRetries = 8;

                function tryInitialize() {
                    if (retryCount >= maxRetries) {
                        console.error('Failed to initialize charts after ' + maxRetries + ' attempts');
                        return;
                    }

                    // Check if required elements and data are available
                    var elementsExist = document.querySelector("#gaugeControl") &&
                        document.querySelector("#chartRiskProgression");

                    if (!elementsExist || typeof dashboardData === 'undefined') {
                        console.log('Retrying chart initialization... attempt ' + (retryCount + 1));
                        retryCount++;
                        setTimeout(tryInitialize, 250);
                        return;
                    }

                    // If we have everything, initialize charts
                    try {
                        initializeGauges();
                        initializeCharts();
                        initializeExportPrint();
                        console.log('All charts initialized successfully');
                    } catch (error) {
                        console.error('Error during chart initialization:', error);
                    }
                }

                // Start the initialization
                tryInitialize();
            }

            // Start initialization
            initializeWithRetry();
        };

        // Cleanup method that can be called externally
        this.cleanup = function () {
            // Access chartInstances through the modal manager if needed
            if (_modalManager) {
                var modal = _modalManager.getModal();
                modal.off('hidden.bs.modal'); // Remove event handlers
            }
        };
    };
})(jQuery);