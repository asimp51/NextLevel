(function ($) {
    app.modals.DailyPerformanceModal = function () {

        var _salesDashboardService = abp.services.app.salesDashboard;
        var _modalManager;
        var _planBreakdownChart = null;
        var _interestChart = null;
        var _topValueChart = null;
        var _serviceChart = null;

        this.init = function (modalManager) {
            _modalManager = modalManager;
            var modal = _modalManager.getModal();
            var dateStr = modal.find('#selectedDate').val();

            if (dateStr) {
                loadDailyPerformance(dateStr);
            }

            // Export handlers
            modal.find('#dvpPrint').on('click', function () { window.print(); });
            modal.find('#dvpPng').on('click', exportPng);
            modal.find('#dvpPdf').on('click', exportPdf);
        };

        function loadDailyPerformance(dateStr) {
            _modalManager.setBusy(true);
            _salesDashboardService.getDailyVisitPerformance(dateStr, null)
                .done(function (data) {
                    renderHeader(data, dateStr);
                    renderKpiCards(data);
                    renderPlanBreakdown(data);
                    renderInterestLevels(data.interestLevels);
                    renderTopValues(data.topCompanyValues);
                    renderServiceInterests(data.serviceInterests);
                    renderVisitedCompanies(data);
                })
                .always(function () {
                    _modalManager.setBusy(false);
                });
        }

        function renderHeader(data, dateStr) {
            var dateObj = moment(dateStr);
            $('#dvpTitleDate').html('<i class="fas fa-chart-line mr-2"></i>' + app.localize('DailyVisitPerformance') + ' \u00B7 ' + dateObj.format('ddd DD MMM YYYY'));
            $('#dvpWeekLabel').text(data.weekLabel || '');
            $('#dvpVisitedDateLabel').text(dateObj.format('ddd DD MMM'));
        }

        function renderKpiCards(data) {
            $('#dvpPlanned').text(data.plannedVisits);
            var totalPlanned = data.plannedCount + data.unplannedCount;
            $('#dvpPlannedDesc').text('(' + data.plannedCount + ' ' + app.localize('Planned').toLowerCase() + ' + ' + data.unplannedCount + ' ' + app.localize('Unplanned').toLowerCase() + ')');

            $('#dvpConducted').text(data.conductedVisits);
            if (totalPlanned > 0) {
                var pct = Math.round((data.conductedVisits / totalPlanned) * 100);
                $('#dvpConductedDesc').text(pct + '% of planned & unplanned executed');
            }

            $('#dvpOpenTasks').text(data.openTasks);

            // Estimated value
            var valStr = '$' + numberWithCommas(data.estimatedValueToday);
            if (data.estimatedValueCurrency && data.estimatedValueCurrency !== 'USD') {
                valStr += ' \u00B7 ' + numberWithCommas(Math.round(data.estimatedValueToday * 3.75)) + ' ' + data.estimatedValueCurrency;
            }
            $('#dvpEstimatedValue').text(valStr);
            $('#dvpEstimatedDesc').text(app.localize('FromOpportunities').replace('{0}', data.opportunitiesCount));

            // Badges
            $('#dvpTasksBadge').html('<i class="fas fa-clipboard-list mr-1"></i>' + data.openTasks + ' ' + app.localize('OpenTasks').toLowerCase());
            $('#dvpVisitsBadge').html('<i class="fas fa-check mr-1"></i>total ' + data.conductedVisits + ' ' + app.localize('Visits').toLowerCase());
        }

        function renderPlanBreakdown(data) {
            if (_planBreakdownChart) _planBreakdownChart.destroy();

            var pieData = [];
            if (data.plannedCount > 0) pieData.push({ name: app.localize('Planned') + ' ' + data.plannedCount, y: data.plannedCount, color: '#341F97' });
            if (data.unplannedCount > 0) pieData.push({ name: app.localize('Unplanned') + ' ' + data.unplannedCount, y: data.unplannedCount, color: '#fd7e14' });
            if (data.conductedCount > 0) pieData.push({ name: app.localize('Conducted') + ' ' + data.conductedCount, y: data.conductedCount, color: '#28a745' });

            if (pieData.length === 0) {
                $('#dvpPlanBreakdownChart').html('<div class="dvp-empty">' + app.localize('NoData') + '</div>');
                return;
            }

            _planBreakdownChart = Highcharts.chart('dvpPlanBreakdownChart', {
                chart: { type: 'pie', height: 220 },
                title: { text: '' },
                credits: { enabled: false },
                plotOptions: {
                    pie: {
                        innerSize: '55%',
                        allowPointSelect: true,
                        cursor: 'pointer',
                        dataLabels: { enabled: false },
                        showInLegend: true
                    }
                },
                legend: { layout: 'horizontal', align: 'center', verticalAlign: 'bottom', itemStyle: { fontSize: '11px' } },
                series: [{ data: pieData }]
            });

            // Legend text
            var legendParts = [];
            if (data.plannedCount > 0) legendParts.push('<span style="color:#341F97;">\u25CF</span> ' + app.localize('Planned') + ' ' + data.plannedCount);
            if (data.unplannedCount > 0) legendParts.push('<span style="color:#fd7e14;">\u25CF</span> ' + app.localize('Unplanned') + ' ' + data.unplannedCount);
            if (data.conductedCount > 0) legendParts.push('<span style="color:#28a745;">\u25CF</span> ' + app.localize('Conducted') + ' ' + data.conductedCount);
            $('#dvpPlanBreakdownLegend').html(legendParts.join(' &nbsp; '));
        }

        function renderInterestLevels(interestLevels) {
            if (_interestChart) _interestChart.destroy();

            if (!interestLevels || interestLevels.length === 0) {
                $('#dvpInterestChart').html('<div class="dvp-empty">' + app.localize('NoData') + '</div>');
                return;
            }

            var categories = [];
            var data = [];
            var colors = ['#E3F2FD', '#90CAF9', '#42A5F5', '#1976D2', '#0D47A1'];
            var legendItems = [];

            for (var i = 0; i < interestLevels.length; i++) {
                categories.push(interestLevels[i].label);
                data.push({ y: interestLevels[i].count, color: colors[i % colors.length] });
                if (interestLevels[i].count > 0) {
                    legendItems.push('<span style="color:' + colors[i % colors.length] + ';">\u25CF</span> ' +
                        interestLevels[i].label + ' (' + interestLevels[i].percentage + '%) ' + interestLevels[i].count);
                }
            }

            _interestChart = Highcharts.chart('dvpInterestChart', {
                chart: { type: 'column', height: 250 },
                title: { text: '' },
                credits: { enabled: false },
                xAxis: { categories: categories, labels: { style: { fontSize: '10px' } } },
                yAxis: { min: 0, title: { text: '' }, allowDecimals: false },
                plotOptions: {
                    column: {
                        colorByPoint: true,
                        dataLabels: { enabled: true, style: { fontSize: '11px', fontWeight: '700' } },
                        borderRadius: 4
                    }
                },
                legend: { enabled: false },
                series: [{ name: app.localize('Visits'), data: data }]
            });

            $('#dvpInterestLegend').html(legendItems.join(' &nbsp; '));
        }

        function renderTopValues(topCompanyValues) {
            if (_topValueChart) _topValueChart.destroy();

            if (!topCompanyValues || topCompanyValues.length === 0) {
                $('#dvpTopValueChart').html('<div class="dvp-empty">' + app.localize('NoData') + '</div>');
                return;
            }

            var categories = [];
            var data = [];
            for (var i = 0; i < topCompanyValues.length; i++) {
                categories.push(topCompanyValues[i].companyName);
                data.push(topCompanyValues[i].estimatedValue);
            }

            _topValueChart = Highcharts.chart('dvpTopValueChart', {
                chart: { type: 'bar', height: 250 },
                title: { text: '' },
                credits: { enabled: false },
                xAxis: { categories: categories, labels: { style: { fontSize: '11px' } } },
                yAxis: { min: 0, title: { text: '' } },
                plotOptions: {
                    bar: {
                        color: '#341F97',
                        dataLabels: { enabled: true, format: '${point.y:,.0f}' },
                        borderRadius: 4
                    }
                },
                legend: { enabled: false },
                series: [{ name: app.localize('EstimatedValue'), data: data }]
            });
        }

        function renderServiceInterests(serviceInterests) {
            if (_serviceChart) _serviceChart.destroy();

            if (!serviceInterests || serviceInterests.length === 0) {
                $('#dvpServiceChart').html('<div class="dvp-empty">' + app.localize('NoData') + '</div>');
                return;
            }

            var categories = [];
            var data = [];
            var colors = ['#5c6bc0', '#8d6e63', '#66bb6a', '#42a5f5', '#ff7043', '#ab47bc'];

            for (var i = 0; i < serviceInterests.length; i++) {
                categories.push(serviceInterests[i].serviceName);
                data.push({ y: serviceInterests[i].companyCount, color: colors[i % colors.length] });
            }

            _serviceChart = Highcharts.chart('dvpServiceChart', {
                chart: { type: 'column', height: 280 },
                title: { text: '' },
                credits: { enabled: false },
                xAxis: { categories: categories, labels: { style: { fontSize: '11px' } } },
                yAxis: { min: 0, title: { text: '# ' + app.localize('Companies').toLowerCase() }, allowDecimals: false },
                plotOptions: {
                    column: {
                        colorByPoint: true,
                        dataLabels: { enabled: true, style: { fontSize: '12px', fontWeight: '700' } },
                        borderRadius: 4
                    }
                },
                legend: { enabled: false },
                series: [{ name: app.localize('Companies'), data: data }]
            });
        }

        function renderVisitedCompanies(data) {
            var $list = $('#dvpCompanyList');
            $list.empty();

            var companies = data.visitedCompanies;
            if (!companies || companies.length === 0) {
                $list.html('<div class="dvp-empty"><i class="fas fa-building mr-2"></i>' + app.localize('NoVisitsOnThisDay') + '</div>');
                return;
            }

            for (var i = 0; i < companies.length; i++) {
                var c = companies[i];
                var badgesHtml = '';
                if (c.serviceBadges && c.serviceBadges.length > 0) {
                    for (var j = 0; j < c.serviceBadges.length; j++) {
                        var badgeName = c.serviceBadges[j];
                        var badgeClass = 'dvp-badge-default';
                        var upper = badgeName.toUpperCase();
                        if (upper.indexOf('ISO') >= 0) badgeClass = 'dvp-badge-iso';
                        else if (upper.indexOf('API') >= 0) badgeClass = 'dvp-badge-api';
                        badgesHtml += '<span class="dvp-badge ' + badgeClass + '">' + badgeName + '</span>';
                    }
                }

                var interestPct = c.interestLevel != null ? c.interestLevel + '%' : '';
                var interestColor = '#6c757d';
                if (c.interestLevel >= 75) interestColor = '#28a745';
                else if (c.interestLevel >= 50) interestColor = '#341F97';
                else if (c.interestLevel >= 25) interestColor = '#fd7e14';
                else if (c.interestLevel > 0) interestColor = '#dc3545';

                var iconHtml = '';
                if (c.interestIcon) {
                    iconHtml = '<i class="' + c.interestIcon + ' dvp-interest-icon" style="color:' + interestColor + ';"></i>';
                }

                $list.append(
                    '<div class="dvp-company-row">' +
                    '<div class="dvp-company-name">' + $('<span/>').text(c.companyName).html() + '</div>' +
                    '<div>' + badgesHtml + '</div>' +
                    '<div class="dvp-interest" style="color:' + interestColor + ';">' + interestPct + iconHtml + '</div>' +
                    '</div>'
                );
            }
        }

        function numberWithCommas(x) {
            if (x == null) return '0';
            return x.toString().replace(/\B(?=(\d{3})+(?!\d))/g, ',');
        }

        function exportPng() {
            if (typeof html2canvas !== 'undefined') {
                var el = document.querySelector('.modal-body');
                html2canvas(el).then(function (canvas) {
                    var link = document.createElement('a');
                    link.download = 'daily-performance.png';
                    link.href = canvas.toDataURL();
                    link.click();
                });
            } else {
                abp.notify.warn('html2canvas library not available');
            }
        }

        function exportPdf() {
            window.print();
        }
    };
})(jQuery);
