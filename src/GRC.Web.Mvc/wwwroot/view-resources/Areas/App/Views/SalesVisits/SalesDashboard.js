(function () {
    $(function () {

        var _salesDashboardService = abp.services.app.salesDashboard;
        var outcomeChart = null;
        var weeklyChart = null;
        var dashboardMap = null;

        function loadDashboard() {
            abp.ui.setBusy();
            _salesDashboardService.getSalesDashboard()
                .done(function (result) {
                    renderStatCards(result);
                    renderOutcomeChart(result.outcomeDistribution);
                    renderWeeklyChart(result.weeklyPerformance);
                    renderRecentVisits(result.recentVisits);
                    renderSuggestions(result.suggestions);
                    renderMap(result.visitLocations);
                })
                .always(function () {
                    abp.ui.clearBusy();
                });
        }

        function renderStatCards(data) {
            $('#statTotalVisits').text(data.totalVisitsThisWeek);
            $('#statCompleted').text(data.completedVisitsThisWeek);
            $('#statRemaining').text(data.remainingVisitsThisWeek);
            $('#statNewLeads').text(data.newLeadsThisWeek);

            var total = data.totalVisitsThisWeek + data.remainingVisitsThisWeek;
            if (total > 0) {
                var pct = Math.round((data.completedVisitsThisWeek / total) * 100);
                $('#statCompletedDesc').text(pct + '% of target');
            }
            if (data.remainingVisitsThisWeek > 0) {
                $('#statRemainingDesc').text('to reach target');
            } else {
                $('#statRemainingDesc').text('Target met!');
            }
        }

        function renderOutcomeChart(outcomeData) {
            if (outcomeChart) {
                outcomeChart.destroy();
            }

            var colors = ['#28a745', '#17a2b8', '#ffc107', '#dc3545', '#343a40'];
            var pieData = [];
            if (outcomeData && outcomeData.length > 0) {
                for (var i = 0; i < outcomeData.length; i++) {
                    pieData.push({ name: outcomeData[i].label, y: outcomeData[i].count, color: colors[i % colors.length] });
                }
            }

            outcomeChart = Highcharts.chart('outcomeChart', {
                chart: { type: 'pie', options3d: { enabled: true, alpha: 45, beta: 0 }, height: 300 },
                title: { text: '' },
                credits: { enabled: false },
                plotOptions: { pie: { innerSize: '55%', depth: 45, allowPointSelect: true, cursor: 'pointer', dataLabels: { enabled: true, format: '{point.name}: {point.y}' }, showInLegend: true } },
                legend: { layout: 'horizontal', align: 'center', verticalAlign: 'bottom' },
                series: [{ name: 'Outcomes', data: pieData }]
            });
        }

        function renderWeeklyChart(weeklyData) {
            if (weeklyChart) {
                weeklyChart.destroy();
            }

            var categories = [];
            var visitSeries = [];
            var targetSeries = [];

            if (weeklyData && weeklyData.length > 0) {
                for (var i = 0; i < weeklyData.length; i++) {
                    categories.push(weeklyData[i].dayName);
                    visitSeries.push(weeklyData[i].visits);
                    targetSeries.push(weeklyData[i].target);
                }
            }

            weeklyChart = Highcharts.chart('weeklyChart', {
                chart: { type: 'column', options3d: { enabled: true, alpha: 15, beta: 15, depth: 50 }, height: 300 },
                title: { text: '' },
                credits: { enabled: false },
                xAxis: { categories: categories, crosshair: true },
                yAxis: { min: 0, title: { text: '' }, allowDecimals: false },
                plotOptions: { column: { depth: 25, dataLabels: { enabled: true } } },
                colors: ['#341F97', '#dee2e6'],
                legend: { layout: 'horizontal', align: 'center', verticalAlign: 'top' },
                series: [
                    { name: app.localize('Visits'), data: visitSeries },
                    { name: app.localize('Target'), data: targetSeries }
                ]
            });
        }

        function renderRecentVisits(visits) {
            var $body = $('#recentVisitsBody');
            $body.empty();

            if (!visits || visits.length === 0) {
                $body.append('<tr><td colspan="3" class="text-center text-muted">No recent visits</td></tr>');
                return;
            }

            for (var i = 0; i < visits.length; i++) {
                var v = visits[i];
                var dateStr = v.visitDate ? moment(v.visitDate).format('L') : '';
                var outcome = v.outcome || 0;
                var badgeClass = 'badge-dark';
                var outcomeText = 'No Interest';

                if (outcome >= 80) { badgeClass = 'badge-success'; outcomeText = 'Excellent'; }
                else if (outcome >= 60) { badgeClass = 'badge-info'; outcomeText = 'Good'; }
                else if (outcome >= 40) { badgeClass = 'badge-warning'; outcomeText = 'Average'; }
                else if (outcome > 0) { badgeClass = 'badge-danger'; outcomeText = 'Poor'; }

                $body.append(
                    '<tr>' +
                    '<td>' + dateStr + '</td>' +
                    '<td>' + (v.companyName || '') + '</td>' +
                    '<td><span class="badge ' + badgeClass + '" style="display:inline-block;padding:0.35em 0.65em;font-size:75%;font-weight:700;line-height:1;color:#fff;text-align:center;white-space:nowrap;vertical-align:baseline;border-radius:0.25rem;">' + outcomeText + ' (' + outcome + '%)</span></td>' +
                    '</tr>'
                );
            }
        }

        function renderSuggestions(suggestions) {
            var $container = $('#suggestionsContainer');
            $container.empty();

            if (!suggestions || suggestions.length === 0) {
                $container.html('<div class="text-center text-muted py-3"><i class="fas fa-check-circle"></i> No suggestions at this time</div>');
                return;
            }

            for (var i = 0; i < suggestions.length; i++) {
                var s = suggestions[i];
                $container.append(
                    '<div class="ai-suggestion">' +
                    '<div class="d-flex align-items-start">' +
                    '<i class="' + (s.icon || 'fas fa-lightbulb') + ' mr-3 mt-1" style="color:#341F97;font-size:1.2rem;"></i>' +
                    '<div>' +
                    '<strong>' + s.title + '</strong>' +
                    '<p class="mb-0 mt-1 text-muted" style="font-size:0.9rem;">' + s.description + '</p>' +
                    '</div>' +
                    '</div>' +
                    '</div>'
                );
            }
        }

        function renderMap(locations) {
            if (dashboardMap) {
                dashboardMap.remove();
            }

            // Center on Bahrain by default
            dashboardMap = L.map('dashboardMap').setView([26.0667, 50.5577], 11);

            L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
                attribution: '&copy; OpenStreetMap contributors'
            }).addTo(dashboardMap);

            if (!locations || locations.length === 0) {
                return;
            }

            var bounds = [];
            for (var i = 0; i < locations.length; i++) {
                var loc = locations[i];
                if (loc.latitude && loc.longitude) {
                    var outcome = loc.outcome || 0;
                    var color = outcome >= 80 ? '#28a745' : outcome >= 60 ? '#17a2b8' : outcome >= 40 ? '#ffc107' : outcome > 0 ? '#dc3545' : '#6c757d';

                    var marker = L.circleMarker([loc.latitude, loc.longitude], {
                        radius: 8,
                        fillColor: color,
                        color: '#fff',
                        weight: 2,
                        fillOpacity: 0.8
                    }).addTo(dashboardMap);

                    var dateStr = loc.visitDate ? moment(loc.visitDate).format('L') : '';
                    marker.bindPopup('<strong>' + loc.companyName + '</strong><br>' + dateStr + '<br>Outcome: ' + outcome + '%');

                    bounds.push([loc.latitude, loc.longitude]);
                }
            }

            if (bounds.length > 0) {
                dashboardMap.fitBounds(bounds, { padding: [20, 20] });
            }
        }

        // Load on page ready
        loadDashboard();
    });
})();
