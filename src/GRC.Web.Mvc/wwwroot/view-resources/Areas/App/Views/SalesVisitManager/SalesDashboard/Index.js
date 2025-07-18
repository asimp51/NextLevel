(function () {
    $(function () {

        var _salesDashboardService = abp.services.app.salesDashboard;
        var _$fromDate = $('#fromDate');
        var _$toDate = $('#toDate');
        var _$refreshButton = $('#refreshDashboard');

        var _visitsChart = null;
        var _outcomeChart = null;

        // Initialize date pickers
        _$fromDate.datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd'
        }).on('changeDate', function () {
            refreshDashboard();
        });

        _$toDate.datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd'
        }).on('changeDate', function () {
            refreshDashboard();
        });

        // Set default date range (last 30 days)
        var today = new Date();
        var lastMonth = new Date(today.getFullYear(), today.getMonth() - 1, today.getDate());
        _$fromDate.datepicker('setDate', lastMonth);
        _$toDate.datepicker('setDate', today);

        function refreshDashboard() {
            var fromDate = _$fromDate.val() ? new Date(_$fromDate.val()) : null;
            var toDate = _$toDate.val() ? new Date(_$toDate.val()) : null;

            // Show loading indicators
            showLoadingIndicators();

            _salesDashboardService.getSalesDashboard(fromDate, toDate)
                .done(function (result) {
                    updateKPIs(result);
                    updateCharts(result);
                    updatePerformanceTable(result.areaPerformance);
                    updateRecentVisitsTable(result.recentVisits);
                })
                .always(function () {
                    hideLoadingIndicators();
                });
        }

        function updateKPIs(data) {
            $('#totalVisits').text(data.totalVisits || 0);
            $('#averageOutcome').text(data.averageOutcome || 0);
            $('#uniqueCompanies').text(data.uniqueCompanies || 0);
            $('#highInterestCompanies').text(data.highInterestCompanies || 0);
        }

        function updateCharts(data) {
            updateVisitsChart(data.visitsOverTime);
            updateOutcomeChart(data.outcomeDistribution);
        }

        function updateVisitsChart(visitsData) {
            var ctx = document.getElementById('visitsChart').getContext('2d');
            
            if (_visitsChart) {
                _visitsChart.destroy();
            }

            _visitsChart = new Chart(ctx, {
                type: 'line',
                data: {
                    labels: visitsData.map(function (item) {
                        return moment(item.date).format('MMM DD');
                    }),
                    datasets: [{
                        label: 'Visits',
                        data: visitsData.map(function (item) {
                            return item.count;
                        }),
                        borderColor: 'rgb(75, 192, 192)',
                        backgroundColor: 'rgba(75, 192, 192, 0.2)',
                        tension: 0.1
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    scales: {
                        y: {
                            beginAtZero: true
                        }
                    }
                }
            });
        }

        function updateOutcomeChart(outcomeData) {
            var ctx = document.getElementById('outcomeChart').getContext('2d');
            
            if (_outcomeChart) {
                _outcomeChart.destroy();
            }

            _outcomeChart = new Chart(ctx, {
                type: 'doughnut',
                data: {
                    labels: outcomeData.map(function (item) {
                        return item.outcomeText;
                    }),
                    datasets: [{
                        data: outcomeData.map(function (item) {
                            return item.count;
                        }),
                        backgroundColor: [
                            '#FF6384',
                            '#36A2EB',
                            '#FFCE56',
                            '#4BC0C0',
                            '#9966FF',
                            '#FF9F40'
                        ]
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    plugins: {
                        legend: {
                            position: 'bottom'
                        }
                    }
                }
            });
        }

        function updatePerformanceTable(areaPerformance) {
            var tbody = $('#performanceTable tbody');
            tbody.empty();

            if (areaPerformance && areaPerformance.length > 0) {
                areaPerformance.forEach(function (area) {
                    var row = $('<tr>');
                    row.append($('<td>').text(area.areaName));
                    row.append($('<td>').text(area.totalVisits));
                    row.append($('<td>').text(area.averageOutcome + '%'));
                    row.append($('<td>').text(area.uniqueCompanies));
                    row.append($('<td>').text(area.highInterestCompanies));
                    tbody.append(row);
                });
            } else {
                tbody.append($('<tr><td colspan="5" class="text-center">No data available</td></tr>'));
            }
        }

        function updateRecentVisitsTable(recentVisits) {
            var tbody = $('#recentVisitsTable tbody');
            tbody.empty();

            if (recentVisits && recentVisits.length > 0) {
                recentVisits.forEach(function (visit) {
                    var row = $('<tr>');
                    row.append($('<td>').text(moment(visit.visitDate).format('YYYY-MM-DD')));
                    row.append($('<td>').text(visit.salesUserName));
                    row.append($('<td>').text(visit.salesCompanyName));
                    row.append($('<td>').html('<span class="badge badge-info">' + visit.outcomeText + '</span>'));
                    
                    var servicesCell = $('<td>');
                    if (visit.services && visit.services.length > 0) {
                        visit.services.forEach(function (service) {
                            servicesCell.append($('<span class="badge badge-secondary mr-1">').text(service.name));
                        });
                    }
                    row.append(servicesCell);
                    
                    tbody.append(row);
                });
            } else {
                tbody.append($('<tr><td colspan="5" class="text-center">No recent visits</td></tr>'));
            }
        }

        function showLoadingIndicators() {
            $('#totalVisits, #averageOutcome, #uniqueCompanies, #highInterestCompanies').html('<i class="fa fa-spinner fa-spin"></i>');
        }

        function hideLoadingIndicators() {
            // KPIs will be updated by updateKPIs function
        }

        // Event handlers
        _$refreshButton.click(function (e) {
            e.preventDefault();
            refreshDashboard();
        });

        // Initial load
        refreshDashboard();
    });
})();