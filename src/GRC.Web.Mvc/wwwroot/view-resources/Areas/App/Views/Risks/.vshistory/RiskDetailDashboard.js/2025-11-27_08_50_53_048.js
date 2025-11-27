/**
 * Single Risk Detail Dashboard
 * Features: Heat Map, ApexCharts Gauges, Charts, Task List
 */

(function () {
    $(function () {
        var _dashboardService = {
            // Heat map is now rendered by RiskMatrixTool ViewComponent
            // No custom initialization needed

            initializeGauges: function () {
                // Control Effectiveness Gauge
                var optionsControl = {
                    series: [Math.round(dashboardData.controlEffectiveness)],
                    chart: {
                        height: 200,
                        type: 'radialBar',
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
                var chartControl = new ApexCharts(document.querySelector("#gaugeControl"), optionsControl);
                chartControl.render();

                // Mitigation Progress Gauge
                var optionsMitigation = {
                    series: [Math.round(dashboardData.mitigationProgress)],
                    chart: {
                        height: 200,
                        type: 'radialBar',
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
                var chartMitigation = new ApexCharts(document.querySelector("#gaugeMitigation"), optionsMitigation);
                chartMitigation.render();

                // Risk Reduction Gauge
                var optionsRiskReduction = {
                    series: [Math.round(dashboardData.riskReduction)],
                    chart: {
                        height: 200,
                        type: 'radialBar',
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
                var chartRiskReduction = new ApexCharts(document.querySelector("#gaugeRiskReduction"), optionsRiskReduction);
                chartRiskReduction.render();
            },

            initializeCharts: function () {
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
                var chartProgression = new ApexCharts(document.querySelector("#chartRiskProgression"), optionsProgression);
                chartProgression.render();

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
                var chartTasks = new ApexCharts(document.querySelector("#chartTasksBreakdown"), optionsTasks);
                chartTasks.render();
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
