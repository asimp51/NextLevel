(function ($) {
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

                // Re-render charts after modal is fully visible to ensure correct dimensions
                setTimeout(function() {
                    refreshCharts();
                }, 300);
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
                    initializeThemeToggle();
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

                    // Ensure it has basic styling - SMALLER GAUGES
                    if (!element.style.height) {
                        element.style.height = '180px'; // Reduced from 200px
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
            // Control Effectiveness Gauge - SMALLER
            var controlValue = Math.max(0, Math.min(100, Math.round(dashboardData.controlEffectiveness || 0)));
            var optionsControl = {
                series: [controlValue],
                chart: {
                    type: 'radialBar',
                    height: 180, // Reduced from 200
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
                                fontSize: '24px', // Slightly smaller font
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

            // Mitigation Progress Gauge - SMALLER
            var mitigationValue = Math.max(0, Math.min(100, Math.round(dashboardData.mitigationProgress || 0)));
            var optionsMitigation = {
                series: [mitigationValue],
                chart: {
                    type: 'radialBar',
                    height: 180, // Reduced from 200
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
                                fontSize: '24px', // Slightly smaller font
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

            // Risk Reduction Gauge - SMALLER
            var riskReductionValue = Math.max(0, Math.min(100, Math.round(dashboardData.riskReduction || 0)));
            var optionsRiskReduction = {
                series: [riskReductionValue],
                chart: {
                    type: 'radialBar',
                    height: 180, // Reduced from 200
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
                                fontSize: '24px', // Slightly smaller font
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

                    // SMALLER CHART SIZES
                    if (selector === '#chartRiskProgression') {
                        element.style.height = '250px'; // Reduced from 350px
                    } else {
                        element.style.height = '180px'; // Reduced from 200px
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
            // Risk Progression Line Chart - SMALLER
            var optionsProgression = {
                series: [{
                    name: 'Risk Score',
                    data: dashboardData.riskProgression.ScoreValues || []
                }],
                chart: {
                    height: 250, // Reduced from 350
                    type: 'line',
                    toolbar: {
                        show: true
                    },
                    animations: {
                        enabled: false
                    }
                },
                stroke: {
                    width: 2, // Thinner line
                    curve: 'smooth'
                },
                xaxis: {
                    categories: dashboardData.riskProgression.Categories || [],
                },
                colors: ['#007BFF'],
                markers: {
                    size: 4, // Smaller markers
                    colors: ['#007BFF', '#FFC107', '#28A745'],
                    strokeColors: '#fff',
                    strokeWidth: 1, // Thinner stroke
                    hover: {
                        size: 6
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
                            return val + ' (L' + likelihood + ' × C' + consequence + ')';
                        }
                    }
                }
            };

            var chartProgressionEl = document.querySelector("#chartRiskProgression");
            if (chartProgressionEl && !chartInstances.chartProgression) {
                chartInstances.chartProgression = new ApexCharts(chartProgressionEl, optionsProgression);
                chartInstances.chartProgression.render();
            }

            // Tasks Breakdown Donut Chart - SMALLER
            var optionsTasks = {
                series: [
                    dashboardData.tasksBreakdown.Completed || 0,
                    dashboardData.tasksBreakdown.InProgress || 0,
                    dashboardData.tasksBreakdown.Pending || 0,
                    dashboardData.tasksBreakdown.Overdue || 0
                ],
                chart: {
                    type: 'donut',
                    height: 180, // Reduced from 200
                    animations: {
                        enabled: false
                    }
                },
                labels: ['Completed', 'In Progress', 'Pending', 'Overdue'],
                colors: ['#28A745', '#007BFF', '#FFC107', '#DC3545'],
                legend: {
                    position: 'bottom',
                    fontSize: '12px' // Smaller legend font
                },
                plotOptions: {
                    pie: {
                        donut: {
                            size: '60%' // Smaller donut hole
                        }
                    }
                },
                dataLabels: {
                    enabled: true,
                    style: {
                        fontSize: '10px' // Smaller data labels
                    }
                },
                responsive: [{
                    breakpoint: 480,
                    options: {
                        chart: {
                            width: 150
                        },
                        legend: {
                            position: 'bottom',
                            fontSize: '10px'
                        }
                    }
                }]
            };

            var chartTasksEl = document.querySelector("#chartTasksBreakdown");
            if (chartTasksEl && !chartInstances.chartTasks) {
                chartInstances.chartTasks = new ApexCharts(chartTasksEl, optionsTasks);
                chartInstances.chartTasks.render();
            }
        }

        function initializeThemeToggle() {
            console.log('Initializing theme toggle...');

            // Wait for DOM to be ready
            setTimeout(function() {
                // Load saved theme preference
                var savedTheme = localStorage.getItem('riskDashboardTheme') || 'light';
                var modalBody = $('#AuditReportScroll');
                var themeToggle = $('#themeToggle');
                var themeLabel = $('#themeLabel');

                console.log('Theme toggle element found:', themeToggle.length > 0);

                if (savedTheme === 'dark') {
                    modalBody.addClass('dark-mode');
                    themeToggle.prop('checked', true);
                    themeLabel.html('<i class="fas fa-sun mr-1"></i> Dark Mode');
                }

                // Theme toggle switch change handler - Use event delegation on parent
                $('#AuditReportScroll').off('change', '#themeToggle').on('change', '#themeToggle', function () {
                    console.log('Theme toggle clicked');
                    var isChecked = $(this).is(':checked');

                    if (isChecked) {
                        // Switch to Dark Mode
                        modalBody.addClass('dark-mode');
                        themeLabel.html('<i class="fas fa-sun mr-1"></i> Dark Mode');
                        localStorage.setItem('riskDashboardTheme', 'dark');
                    } else {
                        // Switch to Light Mode
                        modalBody.removeClass('dark-mode');
                        themeLabel.html('<i class="fas fa-moon mr-1"></i> Light Mode');
                        localStorage.setItem('riskDashboardTheme', 'light');
                    }
                });
            }, 100);
        }

        function initializeExportPrint() {
            // Export to PDF functionality
            $(document).off('click', '#btnExportPDF').on('click', '#btnExportPDF', function () {
                var printContents = $('.card-custom').clone();
                printContents.find('.btn').remove();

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

        function refreshCharts() {
            console.log('Refreshing charts after modal load...');

            try {
                // Re-render Risk Progression Chart
                if (chartInstances.chartProgression) {
                    console.log('Re-rendering Risk Progression chart');
                    chartInstances.chartProgression.updateOptions({
                        chart: {
                            width: '100%'
                        }
                    });
                    chartInstances.chartProgression.render();
                }

                // Re-render Tasks Breakdown Chart
                if (chartInstances.chartTasks) {
                    console.log('Re-rendering Tasks Breakdown chart');
                    chartInstances.chartTasks.updateOptions({
                        chart: {
                            width: '100%'
                        }
                    });
                    chartInstances.chartTasks.render();
                }

                console.log('Charts refreshed successfully');
            } catch (error) {
                console.error('Error refreshing charts:', error);
            }
        }
    };
})(jQuery);