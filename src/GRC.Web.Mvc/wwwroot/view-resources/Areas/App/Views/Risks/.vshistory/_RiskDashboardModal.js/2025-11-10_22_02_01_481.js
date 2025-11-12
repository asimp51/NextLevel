ï»¿(function ($) {
    app.modals.ViewDashboard = function () {
        var _modalManager;
        var chartInstances = {};
        var initializationAttempted = false;

        this.init = function (modalManager) {
            _modalManager = modalManager;
            var modal = _modalManager.getModal();

            if (initializationAttempted) {
                console.log('Initialization already attempted, skipping...');
                return;
            }
            initializationAttempted = true;

            // Initialize chart instances
            chartInstances = {
                gaugeControl: null,
                gaugeMitigation: null,
                gaugeRiskReduction: null,
                chartProgression: null,
                chartTasks: null
            };

            // Cleanup when modal closes
            modal.on('hidden.bs.modal', function () {
                cleanupCharts();
                initializationAttempted = false;
            });

            // Wait for modal to be fully shown
            modal.on('shown.bs.modal', function () {
                console.log('Modal shown, initializing charts...');
                initializeDashboard();
            });

            // Also try immediate initialization as fallback
            setTimeout(function () {
                if (!modal.hasClass('show')) {
                    console.log('Modal not fully shown, waiting for shown event...');
                    return;
                }
                initializeDashboard();
            }, 100);
        };

        function cleanupCharts() {
            console.log('Cleaning up charts...');
            Object.keys(chartInstances).forEach(function (chartName) {
                if (chartInstances[chartName]) {
                    try {
                        chartInstances[chartName].destroy();
                        chartInstances[chartName] = null;
                    } catch (e) {
                        console.warn('Error destroying chart ' + chartName + ':', e);
                    }
                }
            });
        }

        function initializeDashboard() {
            var maxRetries = 10;
            var retryCount = 0;

            function attemptInitialization() {
                if (retryCount >= maxRetries) {
                    console.error('Failed to initialize dashboard after ' + maxRetries + ' attempts');
                    return;
                }

                // Check if all required elements exist and are visible
                var requiredElements = [
                    '#gaugeControl', '#gaugeMitigation', '#gaugeRiskReduction',
                    '#chartRiskProgression', '#chartTasksBreakdown'
                ];

                var allElementsReady = requiredElements.every(function (selector) {
                    var element = document.querySelector(selector);
                    return element &&
                        element.offsetWidth > 0 &&
                        element.offsetHeight > 0 &&
                        element.isConnected;
                });

                if (!allElementsReady || typeof dashboardData === 'undefined') {
                    console.log('Elements or data not ready, retrying... (' + (retryCount + 1) + '/' + maxRetries + ')');
                    retryCount++;
                    setTimeout(attemptInitialization, 200);
                    return;
                }

                console.log('All elements ready, initializing charts...');

                try {
                    initializeGauges();
                    initializeCharts();
                    initializeExportPrint();
                    console.log('Dashboard initialized successfully');
                } catch (error) {
                    console.error('Error during dashboard initialization:', error);
                }
            }

            attemptInitialization();
        }

        function initializeGauges() {
            console.log('Initializing gauges...');

            // Ensure containers are clean and ready
            var gaugeSelectors = ['#gaugeControl', '#gaugeMitigation', '#gaugeRiskReduction'];

            gaugeSelectors.forEach(function (selector) {
                var element = document.querySelector(selector);
                if (element) {
                    // Completely reset the element
                    element.innerHTML = '';
                    element.style.cssText = '';

                    // Ensure it has basic styling
                    if (!element.style.height) {
                        element.style.height = '200px';
                    }
                    if (!element.style.width) {
                        element.style.width = '100%';
                    }
                }
            });

            // Wait a frame to ensure DOM is updated
            setTimeout(function () {
                try {
                    createGaugeCharts();
                } catch (error) {
                    console.error('Error in createGaugeCharts:', error);
                }
            }, 50);
        }

        function createGaugeCharts() {
            // Control Effectiveness Gauge
            var controlValue = Math.max(0, Math.min(100, Math.round(dashboardData.controlEffectiveness || 0)));
            var optionsControl = {
                series: [controlValue],
                chart: {
                    type: 'radialBar',
                    height: 200,
                    parentHeightOffset: 0,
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
                colors: ['#FFC107'],
            };

            var gaugeControlEl = document.querySelector("#gaugeControl");
            if (gaugeControlEl && !chartInstances.gaugeControl) {
                chartInstances.gaugeControl = new ApexCharts(gaugeControlEl, optionsControl);
                chartInstances.gaugeControl.render();
            }

            // Mitigation Progress Gauge
            var mitigationValue = Math.max(0, Math.min(100, Math.round(dashboardData.mitigationProgress || 0)));
            var optionsMitigation = {
                series: [mitigationValue],
                chart: {
                    type: 'radialBar',
                    height: 200,
                    parentHeightOffset: 0,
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
            if (gaugeMitigationEl && !chartInstances.gaugeMitigation) {
                chartInstances.gaugeMitigation = new ApexCharts(gaugeMitigationEl, optionsMitigation);
                chartInstances.gaugeMitigation.render();
            }

            // Risk Reduction Gauge
            var riskReductionValue = Math.max(0, Math.min(100, Math.round(dashboardData.riskReduction || 0)));
            var optionsRiskReduction = {
                series: [riskReductionValue],
                chart: {
                    type: 'radialBar',
                    height: 200,
                    parentHeightOffset: 0,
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
            if (gaugeRiskReductionEl && !chartInstances.gaugeRiskReduction) {
                chartInstances.gaugeRiskReduction = new ApexCharts(gaugeRiskReductionEl, optionsRiskReduction);
                chartInstances.gaugeRiskReduction.render();
            }
        }

        function initializeCharts() {
            console.log('Initializing charts...');

            // Ensure containers are clean and ready
            var chartSelectors = ['#chartRiskProgression', '#chartTasksBreakdown'];

            chartSelectors.forEach(function (selector) {
                var element = document.querySelector(selector);
                if (element) {
                    element.innerHTML = '';
                    element.style.cssText = '';

                    if (!element.style.height) {
                        element.style.height = '350px';
                    }
                    if (!element.style.width) {
                        element.style.width = '100%';
                    }
                }
            });

            // Wait a frame to ensure DOM is updated
            setTimeout(function () {
                try {
                    createLineAndDonutCharts();
                } catch (error) {
                    console.error('Error in createLineAndDonutCharts:', error);
                }
            }, 50);
        }

        function createLineAndDonutCharts() {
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
                }
            };

            var chartProgressionEl = document.querySelector("#chartRiskProgression");
            if (chartProgressionEl && !chartInstances.chartProgression) {
                chartInstances.chartProgression = new ApexCharts(chartProgressionEl, optionsProgression);
                chartInstances.chartProgression.render();
            }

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
            if (chartTasksEl && !chartInstances.chartTasks) {
                chartInstances.chartTasks = new ApexCharts(chartTasksEl, optionsTasks);
                chartInstances.chartTasks.render();
            }
        }

        function initializeExportPrint() {
            // Export to PDF functionality
            $(document).off('click', '#btnExportPDF').on('click', '#btnExportPDF', function () {
                var printContents = $('.card-custom').clone();
                printContents.find('.btn').remove();

                var printWindow = window.open('', '', 'height=800,width=1200');
                printWindow.document.write('<html><head><title>Risk Detail Dashboard</title>');
                printWindow.document.write('<style>body { font-family: Arial, sans-serif; }</style>');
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
    };
})(jQuery);