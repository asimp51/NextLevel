(function () {
    $(function () {

        var _salesDashboardService = abp.services.app.salesDashboard;
        var _salesTeamsService = abp.services.app.salesTeams;
        var _$teamFilter = $('#teamFilter');
        var _$fromDate = $('#fromDate');
        var _$toDate = $('#toDate');
        var _$refreshButton = $('#refreshDashboard');

        var _teamComparisonChart = null;
        var _outcomeDistributionChart = null;
        var _weeklyTrendsChart = null;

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

        // Load teams for filter
        function loadTeams() {
            _salesTeamsService.getSalesTeamsLookup()
                .done(function (result) {
                    _$teamFilter.empty();
                    _$teamFilter.append('<option value="">@L("AllTeams")</option>');
                    
                    result.items.forEach(function (team) {
                        _$teamFilter.append('<option value="' + team.id + '">' + team.name + '</option>');
                    });
                });
        }

        function refreshDashboard() {
            var teamId = _$teamFilter.val() ? parseInt(_$teamFilter.val()) : null;
            var fromDate = _$fromDate.val() ? new Date(_$fromDate.val()) : null;
            var toDate = _$toDate.val() ? new Date(_$toDate.val()) : null;

            // Show loading indicators
            showLoadingIndicators();

            _salesDashboardService.getManagerDashboard(teamId, fromDate, toDate)
                .done(function (result) {
                    updateSummaryStats(result);
                    updateCharts(result);
                    updateTeamMemberPerformanceTable(result.teamMemberPerformance);
                })
                .always(function () {
                    hideLoadingIndicators();
                });
        }

        function updateSummaryStats(data) {
            $('#totalTeams').text(data.totalTeams || 0);
            $('#totalUsers').text(data.totalUsers || 0);
            $('#totalVisits').text(data.totalVisits || 0);
            $('#averageOutcome').text((data.averageOutcome || 0) + '%');
            $('#topPerformer').text(data.topPerformer || '-');
            $('#highInterestCompanies').text(data.highInterestCompanies || 0);
        }

        function updateCharts(data) {
            updateTeamComparisonChart(data.teamComparison);
            updateOutcomeDistributionChart(data.outcomeDistribution);
            updateWeeklyTrendsChart(data.weeklyTrends);
        }

        function updateTeamComparisonChart(teamData) {
            var ctx = document.getElementById('teamComparisonChart').getContext('2d');
            
            if (_teamComparisonChart) {
                _teamComparisonChart.destroy();
            }

            _teamComparisonChart = new Chart(ctx, {
                type: 'bar',
                data: {
                    labels: teamData.map(function (item) {
                        return item.teamName;
                    }),
                    datasets: [{
                        label: 'Total Visits',
                        data: teamData.map(function (item) {
                            return item.totalVisits;
                        }),
                        backgroundColor: 'rgba(54, 162, 235, 0.6)',
                        borderColor: 'rgba(54, 162, 235, 1)',
                        borderWidth: 1,
                        yAxisID: 'y'
                    }, {
                        label: 'Average Outcome (%)',
                        data: teamData.map(function (item) {
                            return item.averageOutcome;
                        }),
                        backgroundColor: 'rgba(255, 99, 132, 0.6)',
                        borderColor: 'rgba(255, 99, 132, 1)',
                        borderWidth: 1,
                        type: 'line',
                        yAxisID: 'y1'
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    scales: {
                        y: {
                            type: 'linear',
                            display: true,
                            position: 'left',
                            beginAtZero: true
                        },
                        y1: {
                            type: 'linear',
                            display: true,
                            position: 'right',
                            beginAtZero: true,
                            max: 100,
                            grid: {
                                drawOnChartArea: false,
                            },
                        }
                    },
                    plugins: {
                        legend: {
                            position: 'top'
                        }
                    }
                }
            });
        }

        function updateOutcomeDistributionChart(outcomeData) {
            var ctx = document.getElementById('outcomeDistributionChart').getContext('2d');
            
            if (_outcomeDistributionChart) {
                _outcomeDistributionChart.destroy();
            }

            _outcomeDistributionChart = new Chart(ctx, {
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

        function updateWeeklyTrendsChart(weeklyData) {
            var ctx = document.getElementById('weeklyTrendsChart').getContext('2d');
            
            if (_weeklyTrendsChart) {
                _weeklyTrendsChart.destroy();
            }

            _weeklyTrendsChart = new Chart(ctx, {
                type: 'line',
                data: {
                    labels: weeklyData.map(function (item) {
                        return 'Week ' + item.weekNumber;
                    }),
                    datasets: [{
                        label: 'Total Visits',
                        data: weeklyData.map(function (item) {
                            return item.totalVisits;
                        }),
                        borderColor: 'rgb(75, 192, 192)',
                        backgroundColor: 'rgba(75, 192, 192, 0.2)',
                        tension: 0.1
                    }, {
                        label: 'Average Outcome (%)',
                        data: weeklyData.map(function (item) {
                            return item.averageOutcome;
                        }),
                        borderColor: 'rgb(255, 99, 132)',
                        backgroundColor: 'rgba(255, 99, 132, 0.2)',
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
                    },
                    plugins: {
                        legend: {
                            position: 'top'
                        }
                    }
                }
            });
        }

        function updateTeamMemberPerformanceTable(teamMemberPerformance) {
            var tbody = $('#teamMemberPerformanceTable tbody');
            tbody.empty();

            if (teamMemberPerformance && teamMemberPerformance.length > 0) {
                teamMemberPerformance.forEach(function (member) {
                    var row = $('<tr>');
                    row.append($('<td>').text(member.userName));
                    row.append($('<td>').text(member.teamName));
                    row.append($('<td>').text(member.totalVisits));
                    row.append($('<td>').text(member.averageOutcome + '%'));
                    row.append($('<td>').text(member.uniqueCompanies));
                    row.append($('<td>').text(member.highInterestCompanies));
                    row.append($('<td>').text(member.lastVisitDate ? moment(member.lastVisitDate).format('YYYY-MM-DD') : 'N/A'));
                    
                    var performanceCell = $('<td>');
                    var performanceClass = 'badge-secondary';
                    if (member.averageOutcome >= 80) {
                        performanceClass = 'badge-success';
                    } else if (member.averageOutcome >= 60) {
                        performanceClass = 'badge-info';
                    } else if (member.averageOutcome >= 40) {
                        performanceClass = 'badge-warning';
                    } else {
                        performanceClass = 'badge-danger';
                    }
                    performanceCell.html('<span class="badge ' + performanceClass + '">' + getPerformanceText(member.averageOutcome) + '</span>');
                    row.append(performanceCell);
                    
                    tbody.append(row);
                });
            } else {
                tbody.append($('<tr><td colspan="8" class="text-center">No team member data available</td></tr>'));
            }
        }

        function getPerformanceText(averageOutcome) {
            if (averageOutcome >= 80) return 'Excellent';
            if (averageOutcome >= 60) return 'Good';
            if (averageOutcome >= 40) return 'Average';
            return 'Needs Improvement';
        }

        function showLoadingIndicators() {
            $('#totalTeams, #totalUsers, #totalVisits, #averageOutcome, #topPerformer, #highInterestCompanies').html('<i class="fa fa-spinner fa-spin"></i>');
        }

        function hideLoadingIndicators() {
            // Stats will be updated by updateSummaryStats function
        }

        // Event handlers
        _$refreshButton.click(function (e) {
            e.preventDefault();
            refreshDashboard();
        });

        _$teamFilter.change(function () {
            refreshDashboard();
        });

        // Initial load
        loadTeams();
        refreshDashboard();
    });
})();