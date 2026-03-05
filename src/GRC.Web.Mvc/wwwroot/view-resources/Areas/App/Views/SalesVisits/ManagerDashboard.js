(function () {
    $(function () {

        var _salesDashboardService = abp.services.app.salesDashboard;
        var areaChart = null;
        var pipelineFunnelChart = null;
        var outcomeChart = null;
        var weekOverWeekChart = null;
        var heatmapChart = null;
        var ddOutcomeChart = null;
        var teamVisitMap = null;

        function loadManagerDashboard() {
            abp.ui.setBusy();
            _salesDashboardService.getManagerDashboard()
                .done(function (result) {
                    renderStatCards(result);
                    renderLeaderboard(result.leaderboard);
                    renderAreaChart(result.areaPerformance);
                    renderAlerts(result.alerts);
                    renderPipelineFunnel(result.pipelineSummary);
                    renderOutcomeChart(result.outcomeDistribution);
                    renderTeamVisitMap(result.teamVisitLocations);
                    renderWeekOverWeekTrend(result.weekOverWeekTrend);
                    renderOverdueFollowUps(result.overdueFollowUps);
                    renderRevenuePipeline(result.revenuePipeline);
                    renderTeamHeatmap(result.teamActivityHeatmap);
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
            $('#statPipelineRevenue').text(formatCurrency(data.totalPipelineRevenue));
            $('#statOverdueCount').text(data.overdueCount);

            if (data.teamTargetCompletion >= 80) {
                $('#statTargetDesc').text('On track!');
            } else if (data.teamTargetCompletion >= 50) {
                $('#statTargetDesc').text('Needs attention');
            } else {
                $('#statTargetDesc').text('Behind schedule');
            }
        }

        function formatCurrency(val) {
            if (!val || val === 0) return '0';
            if (val >= 1000000) return (val / 1000000).toFixed(1) + 'M';
            if (val >= 1000) return (val / 1000).toFixed(1) + 'K';
            return val.toFixed(0);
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
                if (i === 0) rankBadge = '<span class="badge1 badge-warning mr-2" style="display:inline-block;padding:0.35em 0.65em;font-size:75%;font-weight:700;line-height:1;color:#fff;text-align:center;white-space:nowrap;vertical-align:baseline;border-radius:0.25rem;"><i class="fas fa-crown"></i></span>';
                else rankBadge = '<span class="badge1 badge-secondary mr-2" style="display:inline-block;padding:0.35em 0.65em;font-size:75%;font-weight:700;line-height:1;color:#fff;text-align:center;white-space:nowrap;vertical-align:baseline;border-radius:0.25rem;">#' + (i + 1) + '</span>';

                var progressColor = m.completionPercent >= 80 ? 'bg-success' : m.completionPercent >= 50 ? 'bg-warning' : 'bg-danger';

                $container.append(
                    '<div class="leaderboard-item d-flex align-items-center" data-user-id="' + m.userId + '" title="Click to view details">' +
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

            // Click handler for drill-down
            $container.off('click', '.leaderboard-item').on('click', '.leaderboard-item', function () {
                var userId = $(this).data('user-id');
                if (userId) {
                    loadRepDrillDown(userId);
                }
            });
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

            areaChart = Highcharts.chart('areaChart', {
                chart: { type: 'bar', height: 300 },
                title: { text: '' },
                credits: { enabled: false },
                xAxis: { categories: categories, crosshair: true },
                yAxis: { min: 0, title: { text: '' } },
                plotOptions: { bar: { dataLabels: { enabled: true } } },
                colors: ['#341F97', '#28a745'],
                legend: { layout: 'horizontal', align: 'center', verticalAlign: 'top' },
                series: [
                    { name: app.localize('Visits'), data: visitSeries },
                    { name: app.localize('AvgOutcome'), data: outcomeSeries }
                ]
            });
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

        // --- Pipeline Funnel ---
        function renderPipelineFunnel(data) {
            if (pipelineFunnelChart) {
                pipelineFunnelChart.destroy();
            }

            if (!data || data.length === 0) {
                $('#mgrPipelineFunnelChart').html('<div class="text-center text-muted py-3">No pipeline data</div>');
                return;
            }

            var categories = [];
            var counts = [];
            var colors = [];

            for (var i = 0; i < data.length; i++) {
                categories.push(data[i].label || ('Status ' + data[i].status));
                counts.push(data[i].count);
                colors.push(data[i].color || '#6c757d');
            }

            pipelineFunnelChart = Highcharts.chart('mgrPipelineFunnelChart', {
                chart: { type: 'bar', height: 280 },
                title: { text: '' },
                credits: { enabled: false },
                xAxis: { categories: categories, crosshair: true },
                yAxis: { min: 0, title: { text: '' } },
                plotOptions: {
                    bar: {
                        colorByPoint: true,
                        colors: colors,
                        dataLabels: { enabled: true, format: '{y}' }
                    }
                },
                legend: { enabled: false },
                series: [{ name: app.localize('Companies'), data: counts }]
            });
        }

        // --- Outcome Distribution Pie ---
        function renderOutcomeChart(data) {
            if (outcomeChart) {
                outcomeChart.destroy();
            }

            if (!data || data.length === 0) {
                $('#mgrOutcomeChart').html('<div class="text-center text-muted py-3">No outcome data</div>');
                return;
            }

            var blueGradient = ['#0D47A1', '#1565C0', '#1976D2', '#42A5F5', '#90CAF9', '#E3F2FD', '#F5F5F5'];
            var pieData = [];
            for (var i = 0; i < data.length; i++) {
                if (data[i].count > 0) {
                    pieData.push({
                        name: data[i].label,
                        y: data[i].count,
                        color: blueGradient[i % blueGradient.length]
                    });
                }
            }

            if (pieData.length === 0) {
                $('#mgrOutcomeChart').html('<div class="text-center text-muted py-3">No outcome data</div>');
                return;
            }

            outcomeChart = Highcharts.chart('mgrOutcomeChart', {
                chart: {
                    type: 'pie',
                    height: 280,
                    options3d: { enabled: true, alpha: 45, beta: 0 }
                },
                title: { text: '' },
                credits: { enabled: false },
                plotOptions: {
                    pie: {
                        innerSize: '50%',
                        depth: 35,
                        allowPointSelect: true,
                        cursor: 'pointer',
                        dataLabels: {
                            enabled: true,
                            format: '<b>{point.name}</b>: {point.y}'
                        }
                    }
                },
                series: [{ name: app.localize('Visits'), data: pieData }]
            });
        }

        // --- Team Visit Map ---
        function renderTeamVisitMap(locations) {
            if (teamVisitMap) {
                teamVisitMap.remove();
                teamVisitMap = null;
            }

            // Always initialize the map (same pattern as SalesDashboard)
            var isArabic = abp.localization.currentLanguage.name === 'ar';
            teamVisitMap = L.map('teamVisitMap', { attributionControl: false }).setView([26.0667, 50.5577], 11);

            var tileUrl = isArabic
                ? 'https://mt{s}.google.com/vt/lyrs=m&x={x}&y={y}&z={z}&hl=ar'
                : 'https://mt{s}.google.com/vt/lyrs=m&x={x}&y={y}&z={z}&hl=en';
            L.tileLayer(tileUrl, {
                subdomains: '0123', maxZoom: 20
            }).addTo(teamVisitMap);

            // Force Leaflet to recalculate size after render
            setTimeout(function () {
                teamVisitMap.invalidateSize();
            }, 300);

            if (!locations || locations.length === 0) {
                $('#mapLegend').empty();
                return;
            }

            var repColors = {};
            var bounds = [];

            for (var i = 0; i < locations.length; i++) {
                var loc = locations[i];
                if (!loc.latitude || !loc.longitude) continue;

                repColors[loc.repName] = loc.repColor;
                var latlng = [loc.latitude, loc.longitude];
                bounds.push(latlng);

                var marker = L.circleMarker(latlng, {
                    radius: 8,
                    fillColor: loc.repColor,
                    color: '#fff',
                    weight: 2,
                    opacity: 1,
                    fillOpacity: 0.8
                }).addTo(teamVisitMap);

                var visitDateStr = loc.visitDate ? new Date(loc.visitDate).toLocaleDateString() : '';
                marker.bindPopup(
                    '<strong>' + (loc.companyName || '') + '</strong><br/>' +
                    '<small>' + loc.repName + '</small><br/>' +
                    '<small>' + visitDateStr + '</small>' +
                    (loc.outcome != null ? '<br/><small>Outcome: ' + loc.outcome + '%</small>' : '')
                );
            }

            if (bounds.length > 0) {
                teamVisitMap.fitBounds(bounds, { padding: [20, 20] });
            }

            // Build legend
            var $legend = $('#mapLegend');
            $legend.empty();
            for (var repName in repColors) {
                $legend.append(
                    '<span class="map-legend-item">' +
                    '<span class="map-legend-dot" style="background:' + repColors[repName] + ';"></span>' +
                    repName +
                    '</span>'
                );
            }
        }

        // --- Week-over-Week Trend ---
        function renderWeekOverWeekTrend(data) {
            if (weekOverWeekChart) {
                weekOverWeekChart.destroy();
            }

            if (!data || data.length === 0) {
                $('#weekOverWeekChart').html('<div class="text-center text-muted py-3">No trend data</div>');
                return;
            }

            var categories = [];
            var thisWeekData = [];
            var lastWeekData = [];
            var twoWeeksData = [];

            for (var i = 0; i < data.length; i++) {
                categories.push(data[i].dayName);
                thisWeekData.push(data[i].thisWeek);
                lastWeekData.push(data[i].lastWeek);
                twoWeeksData.push(data[i].twoWeeksAgo);
            }

            weekOverWeekChart = Highcharts.chart('weekOverWeekChart', {
                chart: { height: 300 },
                title: { text: '' },
                credits: { enabled: false },
                xAxis: { categories: categories },
                yAxis: { min: 0, title: { text: app.localize('Visits') } },
                legend: { layout: 'horizontal', align: 'center', verticalAlign: 'top' },
                series: [
                    {
                        name: app.localize('ThisWeek'),
                        type: 'column',
                        data: thisWeekData,
                        color: '#341F97'
                    },
                    {
                        name: app.localize('LastWeek'),
                        type: 'spline',
                        data: lastWeekData,
                        color: '#E91E63',
                        dashStyle: 'Dash'
                    },
                    {
                        name: app.localize('TwoWeeksAgo'),
                        type: 'spline',
                        data: twoWeeksData,
                        color: '#90CAF9',
                        dashStyle: 'Dot'
                    }
                ]
            });
        }

        // --- Overdue Follow-ups ---
        function renderOverdueFollowUps(data) {
            var $tbody = $('#overdueTableBody');
            $tbody.empty();

            if (!data || data.length === 0) {
                $tbody.html('<tr><td colspan="5" class="text-center text-muted py-3">' + app.localize('NoOverdueFollowUps') + '</td></tr>');
                return;
            }

            for (var i = 0; i < data.length; i++) {
                var item = data[i];
                var rowClass = item.daysSinceVisit >= 14 ? 'overdue-row-danger' : 'overdue-row-warning';
                var dateStr = item.lastVisitDate ? new Date(item.lastVisitDate).toLocaleDateString() : app.localize('Never');
                var daysText = item.daysSinceVisit >= 9999 ? app.localize('Never') : item.daysSinceVisit + 'd';

                $tbody.append(
                    '<tr class="' + rowClass + '">' +
                    '<td><strong>' + (item.companyName || '') + '</strong></td>' +
                    '<td>' + (item.areaName || '-') + '</td>' +
                    '<td><span class="badge1" style="display:inline-block;padding:0.35em 0.65em;font-size:75%;font-weight:700;line-height:1;color:#fff;text-align:center;white-space:nowrap;vertical-align:baseline;border-radius:0.25rem;background:#341F97;">' + (item.interestLevel || 0) + '%</span></td>' +
                    '<td>' + dateStr + ' <small class="text-muted">(' + daysText + ')</small></td>' +
                    '<td>' + (item.lastVisitedBy || '-') + '</td>' +
                    '</tr>'
                );
            }
        }

        // --- Revenue Pipeline ---
        function renderRevenuePipeline(data) {
            var $container = $('#revenuePipelineContainer');
            $container.empty();

            if (!data || data.length === 0) {
                $container.html('<div class="text-center text-muted py-3">No revenue data</div>');
                return;
            }

            for (var i = 0; i < data.length; i++) {
                var item = data[i];
                $container.append(
                    '<div class="d-flex align-items-center mb-3 p-2" style="border-left:4px solid ' + (item.color || '#6c757d') + '; border-radius:0 8px 8px 0; background:rgba(0,0,0,0.02);">' +
                    '<i class="fas ' + (item.icon || 'fa-circle') + ' mr-3" style="color:' + (item.color || '#6c757d') + '; font-size:1.2rem;"></i>' +
                    '<div class="flex-grow-1">' +
                    '<strong>' + (item.label || '') + '</strong>' +
                    '<div class="text-muted" style="font-size:0.85rem;">' + item.dealCount + ' ' + app.localize('Deals') + '</div>' +
                    '</div>' +
                    '<div class="text-right">' +
                    '<strong style="font-size:1.1rem;">' + formatCurrency(item.totalValue) + '</strong>' +
                    '</div>' +
                    '</div>'
                );
            }
        }

        // --- Team Activity Heatmap ---
        function renderTeamHeatmap(data) {
            if (heatmapChart) {
                heatmapChart.destroy();
            }

            if (!data || !data.reps || data.reps.length === 0) {
                $('#teamHeatmapChart').html('<div class="text-center text-muted py-3">No heatmap data</div>');
                return;
            }

            var days = data.days || [];
            var repNames = [];
            var heatData = [];

            for (var r = 0; r < data.reps.length; r++) {
                var rep = data.reps[r];
                repNames.push(rep.repName);
                for (var d = 0; d < (rep.dayCounts || []).length; d++) {
                    heatData.push([d, r, rep.dayCounts[d]]);
                }
            }

            heatmapChart = Highcharts.chart('teamHeatmapChart', {
                chart: { type: 'heatmap', height: Math.max(200, 60 * data.reps.length + 80) },
                title: { text: '' },
                credits: { enabled: false },
                xAxis: { categories: days, title: null },
                yAxis: { categories: repNames, title: null, reversed: true },
                colorAxis: {
                    min: 0,
                    minColor: '#FFFFFF',
                    maxColor: '#341F97'
                },
                legend: {
                    align: 'right',
                    layout: 'vertical',
                    verticalAlign: 'top',
                    symbolHeight: 120
                },
                series: [{
                    name: app.localize('Visits'),
                    borderWidth: 1,
                    borderColor: '#dee2e6',
                    data: heatData,
                    dataLabels: {
                        enabled: true,
                        color: '#000000',
                        style: { fontSize: '11px', fontWeight: 'bold', textOutline: 'none' }
                    }
                }]
            });
        }

        // --- Rep Drill-Down ---
        function loadRepDrillDown(userId) {
            abp.ui.setBusy();
            _salesDashboardService.getRepDrillDown({ userId: userId })
                .done(function (result) {
                    showRepDrillDown(result);
                })
                .always(function () {
                    abp.ui.clearBusy();
                });
        }

        function showRepDrillDown(data) {
            $('#ddRepName').html('<i class="fas fa-user-tie mr-2"></i>' + data.name + (data.role ? ' <small class="text-muted">(' + data.role + ')</small>' : ''));
            $('#ddVisits').text(data.visitsThisWeek);
            $('#ddCompletion').text(data.completionPercent + '%');
            $('#ddAvgOutcome').text(data.avgOutcome + '%');
            $('#ddRevenue').text(formatCurrency(data.estimatedRevenue));

            // Mini outcome pie
            if (ddOutcomeChart) {
                ddOutcomeChart.destroy();
            }

            var blueGradient = ['#0D47A1', '#1565C0', '#1976D2', '#42A5F5', '#90CAF9', '#E3F2FD', '#F5F5F5'];
            var pieData = [];
            if (data.outcomeDistribution) {
                for (var i = 0; i < data.outcomeDistribution.length; i++) {
                    if (data.outcomeDistribution[i].count > 0) {
                        pieData.push({
                            name: data.outcomeDistribution[i].label,
                            y: data.outcomeDistribution[i].count,
                            color: blueGradient[i % blueGradient.length]
                        });
                    }
                }
            }

            if (pieData.length > 0) {
                ddOutcomeChart = Highcharts.chart('ddOutcomeChart', {
                    chart: { type: 'pie', height: 150 },
                    title: { text: '' },
                    credits: { enabled: false },
                    plotOptions: {
                        pie: {
                            innerSize: '50%',
                            size: '100%',
                            dataLabels: { enabled: false },
                            showInLegend: false
                        }
                    },
                    series: [{ data: pieData }]
                });
            } else {
                $('#ddOutcomeChart').html('<div class="text-center text-muted" style="padding-top:50px;">No data</div>');
            }

            // Recent visits table
            var $tbody = $('#ddRecentVisitsBody');
            $tbody.empty();
            if (data.recentVisits && data.recentVisits.length > 0) {
                for (var j = 0; j < data.recentVisits.length; j++) {
                    var v = data.recentVisits[j];
                    var dateStr = v.visitDate ? new Date(v.visitDate).toLocaleDateString() : '-';
                    $tbody.append(
                        '<tr>' +
                        '<td>' + dateStr + '</td>' +
                        '<td>' + (v.companyName || '') + '</td>' +
                        '<td>' + (v.outcome != null ? v.outcome + '%' : '-') + '</td>' +
                        '</tr>'
                    );
                }
            } else {
                $tbody.html('<tr><td colspan="3" class="text-center text-muted">No recent visits</td></tr>');
            }

            // Companies covered
            var $companies = $('#ddCompaniesCovered');
            $companies.empty();
            if (data.companiesCovered && data.companiesCovered.length > 0) {
                for (var k = 0; k < data.companiesCovered.length; k++) {
                    $companies.append('<span class="company-badge">' + data.companiesCovered[k] + '</span>');
                }
            } else {
                $companies.html('<div class="text-muted">No companies covered</div>');
            }

            // Show panel
            $('#repDrillDownRow').slideDown(300);
            $('#repDrillDownPanel').slideDown(300);

            // Scroll to panel
            $('html, body').animate({
                scrollTop: $('#repDrillDownRow').offset().top - 100
            }, 300);
        }

        // Close drill-down
        $('#closeDrillDown').on('click', function () {
            $('#repDrillDownPanel').slideUp(300);
            $('#repDrillDownRow').slideUp(300);
        });

        // Load on page ready
        loadManagerDashboard();
    });
})();
