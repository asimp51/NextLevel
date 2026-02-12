(function () {
    $(function () {

        var _salesDashboardService = abp.services.app.salesDashboard;
        var areaChart = null;

        function loadManagerDashboard() {
            abp.ui.setBusy();
            _salesDashboardService.getManagerDashboard()
                .done(function (result) {
                    renderStatCards(result);
                    renderLeaderboard(result.leaderboard);
                    renderAreaChart(result.areaPerformance);
                    renderAlerts(result.alerts);
                })
                .always(function () {
                    abp.ui.clearBusy();
                });
        }

        function renderStatCards(data) {
            $('#statTeamVisits').text(data.totalTeamVisits);
            $('#statTargetCompletion').text(data.teamTargetCompletion + '%');
            $('#statMgrLeads').text(data.totalLeads);
            $('#statActiveReps').text(data.activeSalesReps);

            if (data.teamTargetCompletion >= 80) {
                $('#statTargetDesc').text('On track!');
            } else if (data.teamTargetCompletion >= 50) {
                $('#statTargetDesc').text('Needs attention');
            } else {
                $('#statTargetDesc').text('Behind schedule');
            }
        }

        function renderLeaderboard(leaderboard) {
            var $container = $('#leaderboardContainer');
            $container.empty();

            if (!leaderboard || leaderboard.length === 0) {
                $container.html('<div class="text-center text-muted py-3">No team data this week</div>');
                return;
            }

            for (var i = 0; i < leaderboard.length; i++) {
                var m = leaderboard[i];
                var rankBadge = '';
                if (i === 0) rankBadge = '<span class="badge badge-warning mr-2" style="display:inline-block;padding:0.35em 0.65em;font-size:75%;font-weight:700;line-height:1;color:#fff;text-align:center;white-space:nowrap;vertical-align:baseline;border-radius:0.25rem;"><i class="fas fa-crown"></i></span>';
                else rankBadge = '<span class="badge badge-secondary mr-2" style="display:inline-block;padding:0.35em 0.65em;font-size:75%;font-weight:700;line-height:1;color:#fff;text-align:center;white-space:nowrap;vertical-align:baseline;border-radius:0.25rem;">#' + (i + 1) + '</span>';

                var progressColor = m.completionPercent >= 80 ? 'bg-success' : m.completionPercent >= 50 ? 'bg-warning' : 'bg-danger';

                $container.append(
                    '<div class="leaderboard-item d-flex align-items-center">' +
                    '<div class="mr-3">' + rankBadge + '</div>' +
                    '<div class="flex-grow-1">' +
                    '<div class="d-flex justify-content-between mb-1">' +
                    '<strong>' + m.name + '</strong>' +
                    '<span class="text-muted">' + m.visits + '/' + m.target + ' visits</span>' +
                    '</div>' +
                    '<div class="progress" style="height:6px;">' +
                    '<div class="progress-bar ' + progressColor + '" style="width:' + Math.min(m.completionPercent, 100) + '%;"></div>' +
                    '</div>' +
                    '</div>' +
                    '<div class="ml-3"><strong>' + m.completionPercent + '%</strong></div>' +
                    '</div>'
                );
            }
        }

        function renderAreaChart(areaData) {
            if (areaChart) {
                areaChart.destroy();
            }

            var categories = [];
            var visitSeries = [];
            var outcomeSeries = [];

            if (areaData && areaData.length > 0) {
                for (var i = 0; i < areaData.length; i++) {
                    categories.push(areaData[i].areaName);
                    visitSeries.push(areaData[i].visits);
                    outcomeSeries.push(areaData[i].avgOutcome);
                }
            }

            var options = {
                series: [
                    { name: app.localize('Visits'), data: visitSeries },
                    { name: app.localize('AvgOutcome'), data: outcomeSeries }
                ],
                chart: {
                    type: 'bar',
                    height: 300
                },
                plotOptions: {
                    bar: {
                        horizontal: true,
                        barHeight: '60%',
                        borderRadius: 4
                    }
                },
                yaxis: {
                    categories: categories
                },
                xaxis: {
                    categories: categories
                },
                colors: ['#341F97', '#28a745'],
                legend: {
                    position: 'top'
                },
                noData: {
                    text: 'No area data yet'
                }
            };

            areaChart = new ApexCharts(document.querySelector('#areaChart'), options);
            areaChart.render();
        }

        function renderAlerts(alerts) {
            var $container = $('#alertsContainer');
            $container.empty();

            if (!alerts || alerts.length === 0) {
                $container.html('<div class="text-center text-muted py-3"><i class="fas fa-check-circle text-success"></i> All clear - no alerts</div>');
                return;
            }

            for (var i = 0; i < alerts.length; i++) {
                var a = alerts[i];
                var alertClass = 'alert-info';
                if (a.type === 'warning') alertClass = 'alert-warning';
                else if (a.type === 'success') alertClass = 'alert-success';

                $container.append(
                    '<div class="alert-item ' + alertClass + '">' +
                    '<div class="d-flex align-items-start">' +
                    '<i class="' + (a.icon || 'fas fa-info-circle') + ' mr-3 mt-1"></i>' +
                    '<span>' + a.message + '</span>' +
                    '</div>' +
                    '</div>'
                );
            }
        }

        // Load on page ready
        loadManagerDashboard();
    });
})();
