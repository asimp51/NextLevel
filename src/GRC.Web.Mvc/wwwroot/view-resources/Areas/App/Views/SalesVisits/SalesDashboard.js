(function () {
    $(function () {

        var _salesDashboardService = abp.services.app.salesDashboard;
        var _salesVisitsService = abp.services.app.salesVisits;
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
                    renderPipelineFunnel(result.pipelineSummary);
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

            // Blue gradient: Won → No Interest (deep navy → light)
            var colors = ['#0D47A1', '#1565C0', '#1976D2', '#42A5F5', '#90CAF9', '#E3F2FD', '#F5F5F5'];
            var pieData = [];
            if (outcomeData && outcomeData.length > 0) {
                for (var i = 0; i < outcomeData.length; i++) {
                    if (outcomeData[i].count > 0) {
                        pieData.push({ name: outcomeData[i].label, y: outcomeData[i].count, color: colors[i % colors.length] });
                    }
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
                var badgeBg = '#F5F5F5';
                var badgeText = '#333';
                var outcomeText = app.localize('NoInterest');

                if (outcome === 100) { badgeBg = '#0D47A1'; badgeText = '#fff'; outcomeText = app.localize('Won'); }
                else if (outcome >= 95) { badgeBg = '#1565C0'; badgeText = '#fff'; outcomeText = app.localize('Committed'); }
                else if (outcome >= 75) { badgeBg = '#1976D2'; badgeText = '#fff'; outcomeText = app.localize('HighInterest'); }
                else if (outcome >= 50) { badgeBg = '#42A5F5'; badgeText = '#fff'; outcomeText = app.localize('ModerateInterest'); }
                else if (outcome >= 25) { badgeBg = '#90CAF9'; badgeText = '#333'; outcomeText = app.localize('LowInterest'); }
                else if (outcome > 0) { badgeBg = '#E3F2FD'; badgeText = '#333'; outcomeText = app.localize('LeadQualification'); }

                $body.append(
                    '<tr>' +
                    '<td>' + dateStr + '</td>' +
                    '<td>' + (v.companyName || '') + '</td>' +
                    '<td><span style="display:inline-block;padding:0.35em 0.65em;font-size:75%;font-weight:700;line-height:1;color:' + badgeText + ';background:' + badgeBg + ';text-align:center;white-space:nowrap;vertical-align:baseline;border-radius:0.25rem;">' + outcomeText + ' (' + outcome + '%)</span></td>' +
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
            var isArabic = abp.localization.currentLanguage.name === 'ar';
            dashboardMap = L.map('dashboardMap', { attributionControl: false }).setView([26.0667, 50.5577], 11);

            var tileUrl = isArabic
                ? 'https://mt{s}.google.com/vt/lyrs=m&x={x}&y={y}&z={z}&hl=ar'
                : 'https://mt{s}.google.com/vt/lyrs=m&x={x}&y={y}&z={z}&hl=en';
            L.tileLayer(tileUrl, {
                subdomains: '0123', maxZoom: 20
            }).addTo(dashboardMap);

            if (!locations || locations.length === 0) {
                return;
            }

            var bounds = [];
            for (var i = 0; i < locations.length; i++) {
                var loc = locations[i];
                if (loc.latitude && loc.longitude) {
                    var outcome = loc.outcome || 0;
                    var color = outcome === 100 ? '#0D47A1' : outcome >= 95 ? '#1565C0' : outcome >= 75 ? '#1976D2' : outcome >= 50 ? '#42A5F5' : outcome >= 25 ? '#90CAF9' : outcome > 0 ? '#E3F2FD' : '#F5F5F5';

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

        function renderPipelineFunnel(pipelineSummary) {
            var $el = $('#pipelineFunnelChart');
            if (!pipelineSummary || pipelineSummary.length === 0) {
                $el.html('<div class="text-center text-muted py-3">' + app.localize('NoData') + '</div>');
                return;
            }

            // Sort by status order (Lead→Won→Lost→Dormant)
            pipelineSummary.sort(function (a, b) { return a.status - b.status; });

            var iconMap = {
                1: 'fa-user-plus', 2: 'fa-clipboard-check', 3: 'fa-bullseye',
                4: 'fa-trophy', 5: 'fa-times-circle', 6: 'fa-moon'
            };
            var categories = [];
            var data = [];
            var colors = [];
            for (var i = 0; i < pipelineSummary.length; i++) {
                var item = pipelineSummary[i];
                var icon = iconMap[item.status] || '';
                var labelHtml = icon
                    ? '<i class="fas ' + icon + '" style="margin-right:5px;color:' + (item.color || '#6c757d') + ';"></i>' + (item.label || ('Status ' + item.status))
                    : (item.label || ('Status ' + item.status));
                categories.push(labelHtml);
                data.push(item.count);
                colors.push(item.color || '#6c757d');
            }

            Highcharts.chart('pipelineFunnelChart', {
                chart: { type: 'bar', height: 250 },
                title: { text: '' },
                credits: { enabled: false },
                xAxis: { categories: categories, crosshair: true, labels: { useHTML: true } },
                yAxis: { min: 0, title: { text: '' }, allowDecimals: false },
                plotOptions: {
                    bar: {
                        colorByPoint: true,
                        colors: colors,
                        dataLabels: { enabled: true, format: '{y}' },
                        borderRadius: 4
                    }
                },
                legend: { enabled: false },
                series: [{ name: app.localize('Companies'), data: data }]
            });
        }

        function loadPendingActions() {
            _salesVisitsService.getPendingActions().done(function (actions) {
                renderPendingActions(actions);
            });
        }

        function renderPendingActions(actions) {
            var $container = $('#pendingActionsContainer');
            $container.empty();

            if (!actions || actions.length === 0) {
                $container.html('<div class="text-center text-muted py-3"><i class="fas fa-check-circle mr-2"></i>' + app.localize('NoActionsRightNow') + '</div>');
                $('#pendingActionsBadge').hide();
                return;
            }

            $('#pendingActionsBadge').text(actions.length).show();

            var catLabels = {
                1: app.localize('SendCompanyProductInfo'),
                2: app.localize('SendProposal'),
                3: app.localize('SendQuotation'),
                4: app.localize('ScheduleDemo'),
                5: '',
                10: app.localize('Call'),
                11: app.localize('Visit')
            };

            // Group by status
            var groups = { overdue: [], today: [], upcoming: [] };
            for (var i = 0; i < actions.length; i++) {
                var s = actions[i].status || 'upcoming';
                if (groups[s]) groups[s].push(actions[i]);
                else groups.upcoming.push(actions[i]);
            }

            var sections = [
                { key: 'overdue', label: app.localize('Overdue'), color: '#dc3545', icon: 'fa-exclamation-triangle' },
                { key: 'today', label: app.localize('Today'), color: '#ffc107', icon: 'fa-clock' },
                { key: 'upcoming', label: app.localize('Upcoming'), color: '#28a745', icon: 'fa-calendar-alt' }
            ];

            for (var s = 0; s < sections.length; s++) {
                var sec = sections[s];
                var items = groups[sec.key];
                if (!items || items.length === 0) continue;

                $container.append('<div class="mb-2"><strong style="color:' + sec.color + ';"><i class="fas ' + sec.icon + ' mr-1"></i> ' + sec.label + ' (' + items.length + ')</strong></div>');

                for (var j = 0; j < items.length; j++) {
                    var a = items[j];
                    var catLabel = catLabels[a.actionCategory] || a.description || a.text || '';
                    var desc = a.description || a.text || catLabel;
                    var dueBadge = a.dueDate ? '<span class="badge1 badge-light ml-2">' + a.dueDate + '</span>' : '';
                    var typeIcon = a.actionType === 2 ? (a.actionCategory === 10 ? 'fa-phone' : 'fa-walking') : 'fa-tasks';

                    $container.append(
                        '<div class="d-flex align-items-center py-1 px-2 mb-1 action-row" style="border-left:3px solid ' + sec.color + '; background:rgba(0,0,0,0.02); border-radius:0 4px 4px 0;" data-visit-id="' + a.salesVisitId + '" data-action-index="' + a.actionIndex + '">' +
                        '<input type="checkbox" class="action-complete-check mr-2" style="cursor:pointer;" />' +
                        '<i class="fas ' + typeIcon + ' mr-2" style="color:#6c757d;"></i>' +
                        '<div style="flex:1; min-width:0;">' +
                        '<span style="font-size:13px;">' + $('<span/>').text(desc).html() + '</span>' +
                        dueBadge +
                        '<small class="text-muted ml-2">' + $('<span/>').text(a.companyName || '').html() + '</small>' +
                        '</div>' +
                        '</div>'
                    );
                }
            }
        }

        // Mark action as completed
        $(document).on('change', '.action-complete-check', function () {
            var $row = $(this).closest('.action-row');
            var visitId = parseInt($row.data('visit-id'));
            var actionIndex = parseInt($row.data('action-index'));
            var $check = $(this);

            if ($check.is(':checked')) {
                $row.css({ opacity: 0.5, textDecoration: 'line-through' });
                _salesVisitsService.markActionCompleted({
                    salesVisitId: visitId,
                    actionIndex: actionIndex
                }).done(function () {
                    abp.notify.success(app.localize('ActionCompleted'));
                    setTimeout(function () { $row.slideUp(300, function () { $row.remove(); }); }, 500);
                }).fail(function () {
                    $check.prop('checked', false);
                    $row.css({ opacity: 1, textDecoration: 'none' });
                });
            }
        });

        // Load on page ready
        loadDashboard();
        loadPendingActions();
    });
})();
