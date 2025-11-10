ï»¿(function ($) {
    app.modals.ViewDashboard = function () {

        // Heat map is now rendered by RiskMatrixTool ViewComponent
        // No custom initialization needed
        debugger
        var chartInstances = {
            gaugeControl: null,
            gaugeMitigation: null,
            gaugeRiskReduction: null,
            chartProgression: null,
            chartTasks: null
        };

        function initializeGauges () {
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
            if (chartInstances.gaugeControl) {
                try { chartInstances.gaugeControl.destroy(); } catch(e) {}
            }
            if (chartInstances.gaugeMitigation) {
                try { chartInstances.gaugeMitigation.destroy(); } catch(e) {}
            }
            if (chartInstances.gaugeRiskReduction) {
                try { chartInstances.gaugeRiskReduction.destroy(); } catch(e) {}
            }

            // Completely recreate the container elements
            var gaugeControlParent = document.querySelector("#gaugeControl").parentNode;
            var gaugeMitigationParent = document.querySelector("#gaugeMitigation").parentNode;
            var gaugeRiskReductionParent = document.querySelector("#gaugeRiskReduction").parentNode;

            document.querySelector("#gaugeControl").remove();
            document.querySelector("#gaugeMitigation").remove();
            document.querySelector("#gaugeRiskReduction").remove();

            var newGaugeControl = document.createElement('div');
            newGaugeControl.id = 'gaugeControl';
            gaugeControlParent.appendChild(newGaugeControl);

            var newGaugeMitigation = document.createElement('div');
            newGaugeMitigation.id = 'gaugeMitigation';
            gaugeMitigationParent.appendChild(newGaugeMitigation);

            var newGaugeRiskReduction = document.createElement('div');
            newGaugeRiskReduction.id = 'gaugeRiskReduction';
            gaugeRiskReductionParent.appendChild(newGaugeRiskReduction);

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
            chartInstances.gaugeControl = new ApexCharts(document.querySelector("#gaugeControl"), optionsControl);
            chartInstances.gaugeControl.render();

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
            chartInstances.gaugeMitigation = new ApexCharts(document.querySelector("#gaugeMitigation"), optionsMitigation);
            chartInstances.gaugeMitigation.render();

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
            chartInstances.gaugeRiskReduction = new ApexCharts(document.querySelector("#gaugeRiskReduction"), optionsRiskReduction);
            chartInstances.gaugeRiskReduction.render();
        }

        function initializeCharts () {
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
            if (chartInstances.chartProgression) {
                try { chartInstances.chartProgression.destroy(); } catch(e) {}
            }
            if (chartInstances.chartTasks) {
                try { chartInstances.chartTasks.destroy(); } catch(e) {}
            }

            // Completely recreate the container elements
            var chartProgressionParent = document.querySelector("#chartRiskProgression").parentNode;
            var chartTasksParent = document.querySelector("#chartTasksBreakdown").parentNode;

            document.querySelector("#chartRiskProgression").remove();
            document.querySelector("#chartTasksBreakdown").remove();

            var newChartProgression = document.createElement('div');
            newChartProgression.id = 'chartRiskProgression';
            chartProgressionParent.appendChild(newChartProgression);

            var newChartTasks = document.createElement('div');
            newChartTasks.id = 'chartTasksBreakdown';
            chartTasksParent.appendChild(newChartTasks);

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
        }

        function initializeExportPrint() {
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
        }


        this.init = function () {
            // Wait for modal to be fully rendered AND ApexCharts to be loaded
            var retryCount = 0;
            var maxRetries = 50; // Max 5 seconds (50 * 100ms)
            debugger
            var checkApexCharts = function() {
                retryCount++;

                if (retryCount > maxRetries) {
                    console.error('Timeout waiting for ApexCharts/DOM to be ready');
                    return;
                }

                if (typeof ApexCharts === 'undefined') {
                    console.warn('ApexCharts not loaded yet, retrying...');
                    setTimeout(checkApexCharts, 100);
                    return;
                }

                // ApexCharts is loaded, now check if DOM is ready
                var gaugeElement = document.querySelector("#gaugeControl");
                if (!gaugeElement) {
                    console.warn('DOM not ready yet, retrying...');
                    setTimeout(checkApexCharts, 100);
                    return;
                }

                // Check if element is attached to document and visible (not display:none)
                var isVisible = gaugeElement.offsetParent !== null;
                if (!isVisible) {
                    console.warn('Elements not visible yet (display:none or not in document), retrying... (' + retryCount + '/' + maxRetries + ')');
                    setTimeout(checkApexCharts, 100);
                    return;
                }

                // Both ApexCharts and DOM are ready
                console.log('ApexCharts and DOM ready, initializing charts...');
                initializeGauges();
                initializeCharts();
                initializeExportPrint();
            };

            // Start checking after a small delay
            setTimeout(checkApexCharts, 500);
        }
      
        
    };
})(jQuery);