(function () {
    $(function () {

        var _salesDashboardService = abp.services.app.salesDashboard;
        var _salesRemindersService = abp.services.app.salesReminders;

        // ══════════════════════════════════════════
        // CARD NAVIGATION
        // ══════════════════════════════════════════
        $('.card-3, .hub-pill').on('click', function (e) {
            e.preventDefault();
            var url = $(this).data('url');
            if (url) {
                window.location.href = abp.appPath + url;
            }
        });

        // ══════════════════════════════════════════
        // CURRENT USER NAME
        // ══════════════════════════════════════════
        if (abp.session.user) {
            $('#currentUserName').text(abp.session.user.name || abp.session.user.userName || '');
        }

        // ══════════════════════════════════════════
        // MANAGER DASHBOARD VISIBILITY
        // ══════════════════════════════════════════
        _salesDashboardService.isCurrentUserManager().done(function (isManager) {
            if (isManager) {
                $('#managerDashboardCard').show();
            }
        });

        // ══════════════════════════════════════════
        // LOAD DASHBOARD DATA (cards + notices + stats)
        // ══════════════════════════════════════════
        function loadDashboardData() {
            _salesDashboardService.getSalesDashboard()
                .done(function (data) {
                    // Card chips
                    $('#planningHubChip').text(app.localize('ThisWeek') + ': ' + data.totalVisitsThisWeek + ' ' + app.localize('Visits').toLowerCase());
                    $('#visitLogChip').text(data.completedVisitsThisWeek + ' ' + app.localize('Completed').toLowerCase());

                    // Pipeline summary in footer
                    if (data.pipelineSummary && data.pipelineSummary.length > 0) {
                        var totalPipeline = 0;
                        $.each(data.pipelineSummary, function (i, p) { totalPipeline += p.count; });
                        $('#pipelineLabel').text(app.localize('Pipeline') + ': ' + totalPipeline + ' ' + app.localize('Companies').toLowerCase());
                    }

                    // Daily stats
                    $('#dailyStatsLabel').text(
                        app.localize('DailyStats') + ': ' +
                        data.completedVisitsThisWeek + ' ' + app.localize('VisitsDone').toLowerCase() + ', ' +
                        data.remainingVisitsThisWeek + ' ' + app.localize('VisitsLeft').toLowerCase()
                    );

                    // Render notice board from recent visits
                    renderNotices(data.recentVisits);

                    // Last sync
                    $('#lastSyncLabel').text(app.localize('LastSync') + ': ' + moment().format('HH:mm'));
                });
        }

        // ══════════════════════════════════════════
        // NOTICE BOARD (from recent visits)
        // ══════════════════════════════════════════
        function renderNotices(recentVisits) {
            var $container = $('#noticeItemsContainer');
            $container.empty();

            if (!recentVisits || recentVisits.length === 0) {
                $container.html('<div class="text-center py-3 text-muted" style="font-size:0.85rem;"><i class="fas fa-info-circle mr-1"></i> ' + app.localize('NoRecentVisits') + '</div>');
                return;
            }

            var iconMap = [
                { icon: 'fas fa-handshake', label: '' },
                { icon: 'fas fa-chart-line', label: '' },
                { icon: 'fas fa-building', label: '' },
                { icon: 'fas fa-user-check', label: '' }
            ];

            var max = Math.min(recentVisits.length, 4);
            for (var i = 0; i < max; i++) {
                var visit = recentVisits[i];
                var ic = iconMap[i % iconMap.length];
                var dateStr = visit.visitDate ? moment(visit.visitDate).fromNow() : '';
                var outcomeLabel = getOutcomeLabel(visit.outcome);

                $container.append(
                    '<div class="notice-item">' +
                    '  <div class="notice-icon"><i class="' + ic.icon + '"></i></div>' +
                    '  <div class="notice-content">' +
                    '    <p>' + escapeHtml(visit.companyName || '—') + '</p>' +
                    '    <div class="notice-meta">' +
                    '      <span><i class="far fa-clock mr-1"></i>' + dateStr + '</span>' +
                    '      <span>' + outcomeLabel + '</span>' +
                    '    </div>' +
                    '  </div>' +
                    '</div>'
                );
            }
        }

        function getOutcomeLabel(outcome) {
            if (outcome === null || outcome === undefined) return '';
            if (outcome === 0) return app.localize('NoInterest');
            if (outcome <= 20) return app.localize('LowInterest');
            if (outcome <= 40) return app.localize('ModerateInterest');
            if (outcome <= 60) return app.localize('HighInterest');
            if (outcome <= 80) return app.localize('VeryHighInterest');
            return app.localize('Closed');
        }

        // ══════════════════════════════════════════
        // FOLLOW-UP ACTIONS (from reminders)
        // ══════════════════════════════════════════
        function loadFollowups() {
            _salesRemindersService.getAll({
                minStatusFilter: 0,
                maxStatusFilter: 0,
                maxResultCount: 5,
                skipCount: 0,
                sorting: 'reminderDate asc'
            }).done(function (result) {
                var $container = $('#followupContainer');
                $container.empty();

                if (!result.items || result.items.length === 0) {
                    $container.html('<div class="text-center py-2 text-muted" style="font-size:0.8rem;"><i class="fas fa-check-circle mr-1"></i> ' + app.localize('NoFollowUpsToday') + '</div>');
                    $('#remindersChip').text('0 ' + app.localize('Pending').toLowerCase());
                    return;
                }

                $('#remindersChip').text(result.totalCount + ' ' + app.localize('Pending').toLowerCase());

                $.each(result.items, function (i, item) {
                    var r = item.salesReminder;
                    var timeStr = r.reminderDate ? moment(r.reminderDate).format('HH:mm') : '';
                    var priorityClass = r.priority >= 3 ? ' todo-priority-high' : (r.priority === 2 ? ' todo-priority-medium' : '');
                    var message = r.message || item.salesCompanyName || '—';

                    $container.append(
                        '<div class="todo-row" data-reminder-id="' + r.id + '">' +
                        '  <div class="todo-left">' +
                        '    <span class="todo-check" data-id="' + r.id + '" title="' + app.localize('MarkAsCompleted') + '"></span>' +
                        '    <span class="todo-text' + priorityClass + '">' + escapeHtml(message) + '</span>' +
                        '  </div>' +
                        '  <span class="todo-time">' + timeStr + '</span>' +
                        '</div>'
                    );
                });
            });
        }

        // Mark reminder as complete
        $(document).on('click', '.todo-check', function () {
            var $check = $(this);
            var reminderId = $check.data('id');
            if (!reminderId || $check.hasClass('completed')) return;

            $check.addClass('completed');

            // Get the reminder, update status to 1 (Completed)
            _salesRemindersService.getSalesReminderForEdit({ id: reminderId })
                .done(function (result) {
                    var dto = result.salesReminder;
                    dto.status = 1;
                    dto.completedDate = new Date().toISOString();
                    dto.completedByUserId = abp.session.userId;

                    _salesRemindersService.createOrEdit(dto).done(function () {
                        abp.notify.success(app.localize('ReminderCompleted'));
                        // Fade out the row
                        $check.closest('.todo-row').fadeOut(300, function () {
                            $(this).remove();
                            loadFollowups();
                        });
                    });
                });
        });

        // Quick add follow-up
        $('#quickAddFollowup').on('click', function () {
            window.location.href = abp.appPath + 'App/SalesReminders';
        });

        // ══════════════════════════════════════════
        // COMPANY HUB CHIP (count)
        // ══════════════════════════════════════════
        function loadCompanyCount() {
            try {
                var _salesVisitsService = abp.services.app.salesVisits;
                if (_salesVisitsService && _salesVisitsService.getAllSalesCompanyForTableDropdown) {
                    _salesVisitsService.getAllSalesCompanyForTableDropdown().done(function (companies) {
                        if (companies) {
                            $('#companyHubChip').text(companies.length + ' ' + app.localize('Companies').toLowerCase());
                        }
                    });
                }
            } catch (e) { }
        }

        // ══════════════════════════════════════════
        // TEAM HUB CHIP (active reps)
        // ══════════════════════════════════════════
        function loadTeamData() {
            try {
                _salesDashboardService.getManagerDashboard()
                    .done(function (data) {
                        if (data.activeSalesReps > 0) {
                            $('#teamHubChip').text(app.localize('Collaboration') + ' \u00B7 ' + data.activeSalesReps + ' ' + app.localize('Active').toLowerCase());
                        }
                    });
            } catch (e) { }
        }

        // ══════════════════════════════════════════
        // UTILITY
        // ══════════════════════════════════════════
        function escapeHtml(text) {
            if (!text) return '';
            var div = document.createElement('div');
            div.appendChild(document.createTextNode(text));
            return div.innerHTML;
        }

        // ══════════════════════════════════════════
        // INIT
        // ══════════════════════════════════════════
        loadDashboardData();
        loadFollowups();
        loadCompanyCount();
        loadTeamData();

    });
})();
