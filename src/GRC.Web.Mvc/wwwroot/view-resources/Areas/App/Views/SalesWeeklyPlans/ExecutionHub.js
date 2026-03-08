(function () {
    $(function () {

        var _salesWeeklyPlansService = abp.services.app.salesWeeklyPlans;
        var _salesVisitsService = abp.services.app.salesVisits;
        var _salesRemindersService = abp.services.app.salesReminders;

        // ── State ──
        var currentWeekStart = getMonday(new Date());
        var _weekItems = [];
        var _selectedExecutionDay = null;
        var _pendingPlanItemId = null;
        var _pendingVisitCard = null;
        var _isEditingVisit = false;
        var _currentSalesTeamId = null;
        var _currentPlanId = null;
        var _currentPlanCreatorId = null;
        var _isViewMode = false;

        var _dailyPerformanceModal = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/SalesVisits/DailyPerformanceModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SalesVisits/_DailyPerformanceModal.js',
            modalClass: 'DailyPerformanceModal'
        });

        // ══════════════════════════════════════════
        // PLANS DATATABLE
        // ══════════════════════════════════════════
        var _plansTable = $('#plansTable').DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            ordering: true,
            listAction: {
                ajaxFunction: _salesWeeklyPlansService.getAll,
                inputFilter: function () { return {}; }
            },
            columnDefs: [
                {
                    targets: 0,
                    data: 'salesWeeklyPlan.planName',
                    name: 'planName',
                    defaultContent: '—',
                    render: function (data) { return data ? '<strong>' + $('<span/>').text(data).html() + '</strong>' : '—'; }
                },
                {
                    targets: 1,
                    data: 'salesWeeklyPlan.startDate',
                    name: 'startDate',
                    render: function (data) { return data ? moment(data).format('DD MMM YYYY') : '—'; }
                },
                {
                    targets: 2,
                    data: null,
                    orderable: false,
                    render: function (data) { return data.teamName || data.userName || '—'; }
                },
                {
                    targets: 3,
                    data: 'itemCount',
                    defaultContent: '0',
                    className: 'text-center'
                },
                {
                    targets: 4,
                    data: 'salesWeeklyPlan.status',
                    name: 'status',
                    className: 'text-center',
                    render: function (data) {
                        if (data === 0 || data === null) return '<span class="badge1 badge-secondary">' + app.localize('Draft') + '</span>';
                        if (data === 1) return '<span class="badge1 badge-success">' + app.localize('Active') + '</span>';
                        if (data === 2) return '<span class="badge1 badge-primary">' + app.localize('Completed') + '</span>';
                        return '<span class="badge1 badge-info">' + data + '</span>';
                    }
                },
                {
                    targets: 5,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                        cssClass: '',
                        text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                        items: [
                            {
                                text: app.localize('Execute'),
                                action: function (data) {
                                    enterExecutionMode(data.record, false);
                                }
                            },
                            {
                                text: app.localize('View'),
                                action: function (data) {
                                    enterExecutionMode(data.record, true);
                                }
                            },
                            {
                                text: '<i class="fa fa-edit mr-1"></i>' + app.localize('EditPlan'),
                                visible: function (data) {
                                    return data.record.salesWeeklyPlan.userId && data.record.salesWeeklyPlan.userId == abp.session.userId;
                                },
                                action: function (data) {
                                    window.location.href = abp.appPath + 'App/SalesWeeklyPlans?planId=' + data.record.salesWeeklyPlan.id;
                                }
                            },
                            {}]
                    }
                }
            ]
        });

        function renderTeamMembersInHeader(members) {
            var $container = $('#planInfoTeamMembers');
            $container.empty();
            members.forEach(function (m) {
                var imgUrl = abp.appPath + 'Profile/GetProfilePictureByUser?userId=' + m.userId;
                var card = '<div class="d-inline-flex align-items-center mr-2 mb-1 px-2 py-1" style="background:#f8f9fa;border-radius:16px;border:1px solid #e9ecef;">' +
                    '<img src="' + imgUrl + '" style="width:22px;height:22px;border-radius:50%;object-fit:cover;margin-right:6px;border:1px solid #dee2e6;" ' +
                    'onerror="this.outerHTML=\'<i class=\\\'fas fa-user-circle\\\' style=\\\'font-size:22px;color:#adb5bd;margin-right:6px;\\\'></i>\'" />' +
                    '<span style="font-size:12px;font-weight:500;">' + $('<span/>').text(m.fullName).html() + '</span>' +
                    '</div>';
                $container.append(card);
            });
            $container.show();
        }

        function enterExecutionMode(data, isView) {
            _isViewMode = isView;
            _currentPlanId = data.salesWeeklyPlan.id;
            _currentPlanCreatorId = data.salesWeeklyPlan.userId;
            var startDate = data.salesWeeklyPlan.startDate;
            var endDate = data.salesWeeklyPlan.endDate;
            var planName = data.salesWeeklyPlan.planName || '';
            var label = data.teamName || data.userName || '';

            $('#plansListSection').hide();
            $('#executionSection').show();

            // ── Populate Plan Info Header ──
            $('#planInfoTitle').text(planName);
            $('#planInfoFrom').text(startDate ? moment(startDate).format('dddd DD MMMM, YYYY') : '—');
            $('#planInfoTill').text(endDate ? moment(endDate).format('dddd DD MMMM, YYYY') : (startDate ? moment(startDate).add(6, 'days').format('dddd DD MMMM, YYYY') : '—'));

            // Parse filter context first (needed for responsibility display)
            var filterCtx = null;
            try { filterCtx = data.salesWeeklyPlan.filterContext ? JSON.parse(data.salesWeeklyPlan.filterContext) : null; } catch (e) { }

            // Responsibility (user or team with profile pics)
            var responsibilityName = label || '—';
            $('#planInfoResponsibility').text(responsibilityName);
            $('#planInfoUserPhoto').hide();
            $('#planInfoTeamMembers').hide().empty();

            if (filterCtx) {
                if (filterCtx.userName && filterCtx.userName.length > 0) {
                    // Person mode — show single user with photo
                    $('#planInfoResponsibility').text(filterCtx.userName);
                    var personId = filterCtx.userId || filterCtx.salesTeamId;
                    if (personId) {
                        var userImgUrl = abp.appPath + 'Profile/GetProfilePictureByUser?userId=' + personId;
                        $('#planInfoUserPhoto').attr('src', userImgUrl).show().on('error', function () { $(this).hide(); });
                    }
                } else if (filterCtx.teamName && filterCtx.teamName.length > 0) {
                    // Team mode — show team name and member cards
                    $('#planInfoResponsibility').text(filterCtx.teamName);
                    $('#planInfoUserPhoto').hide();

                    if (filterCtx.teamMembers && filterCtx.teamMembers.length > 0) {
                        renderTeamMembersInHeader(filterCtx.teamMembers);
                    } else if (filterCtx.salesTeamId) {
                        // Fallback: load team members from backend if not stored in context
                        _salesWeeklyPlansService.getTeamMembers(filterCtx.salesTeamId).done(function (members) {
                            if (members && members.length > 0) {
                                var mapped = members.map(function (m) { return { userId: m.id, fullName: m.displayName }; });
                                renderTeamMembersInHeader(mapped);
                            }
                        });
                    }
                }
            } else if (data.salesWeeklyPlan.userId) {
                // No filterContext — use plan's userId
                var imgUrl = abp.appPath + 'Profile/GetProfilePictureByUser?userId=' + data.salesWeeklyPlan.userId;
                $('#planInfoUserPhoto').attr('src', imgUrl).show().on('error', function () { $(this).hide(); });
            }

            if (filterCtx) {
                // Target Sales Areas
                if (filterCtx.areaNames && filterCtx.areaNames.length > 0) {
                    $('#planInfoAreas').text(filterCtx.areaNames.length + ' (' + filterCtx.areaNames.join(', ') + ')');
                    $('#planInfoAreasRow').show();
                } else if (filterCtx.areaIds && filterCtx.areaIds.length > 0) {
                    $('#planInfoAreas').text(filterCtx.areaIds.length + ' area(s)');
                    $('#planInfoAreasRow').show();
                    // Resolve area names from IDs
                    (function (ids) {
                        _salesWeeklyPlansService.getAllSalesAreaForTableDropdown().done(function (allAreas) {
                            var names = [];
                            ids.forEach(function (id) {
                                var found = allAreas.filter(function (a) { return a.id === id; });
                                if (found.length > 0) names.push(found[0].name);
                            });
                            if (names.length > 0) {
                                $('#planInfoAreas').text(names.length + ' (' + names.join(', ') + ')');
                            }
                        });
                    })(filterCtx.areaIds);
                } else {
                    $('#planInfoAreasRow').hide();
                }

                // Target Business Sectors
                if (filterCtx.sectorNames && filterCtx.sectorNames.length > 0) {
                    $('#planInfoSectors').text(filterCtx.sectorNames.length + ' (' + filterCtx.sectorNames.join(', ') + ')');
                    $('#planInfoSectorsRow').show();
                } else if (filterCtx.sectorIds && filterCtx.sectorIds.length > 0) {
                    $('#planInfoSectors').text(filterCtx.sectorIds.length + ' sector(s)');
                    $('#planInfoSectorsRow').show();
                    // Resolve sector names from IDs
                    (function (ids) {
                        _salesWeeklyPlansService.getAllSalesCompanyTypeForTableDropdown().done(function (allSectors) {
                            var names = [];
                            ids.forEach(function (id) {
                                var found = allSectors.filter(function (s) { return s.id === id; });
                                if (found.length > 0) names.push(found[0].name);
                            });
                            if (names.length > 0) {
                                $('#planInfoSectors').text(names.length + ' (' + names.join(', ') + ')');
                            }
                        });
                    })(filterCtx.sectorIds);
                } else {
                    $('#planInfoSectorsRow').hide();
                }
            } else {
                $('#planInfoAreasRow').hide();
                $('#planInfoSectorsRow').hide();
            }

            // Hide action buttons in view mode
            if (_isViewMode) {
                $('#addUnplannedVisitBtn').hide();
                $('#editPlanBtn').hide();
            } else {
                $('#addUnplannedVisitBtn').show();
                // Show Edit Plan button only for the plan creator
                if (_currentPlanCreatorId && abp.session.userId && _currentPlanCreatorId == abp.session.userId) {
                    $('#editPlanBtn').show();
                } else {
                    $('#editPlanBtn').hide();
                }
            }

            // Load plan data by plan ID
            if (startDate) {
                currentWeekStart = new Date(startDate);
            }
            loadPlanById(_currentPlanId);
        }

        // Back to plans button
        $('#backToPlansBtn').on('click', function () {
            $('#executionSection').hide();
            $('#routeOptimizerPanel').removeClass('active');
            $('#routeSummaryColumn').hide();
            $('#checklistColumn').removeClass('col-lg-8').addClass('col-lg-12');
            $('#plansListSection').show();
            _isViewMode = false;
            _currentPlanId = null;
            _currentPlanCreatorId = null;
            _weekItems = [];
            _plansTable.ajax.reload();
        });

        // Edit Plan — navigate to Planning Hub with plan loaded
        $('#editPlanBtn').on('click', function () {
            if (_currentPlanId) {
                window.location.href = abp.appPath + 'App/SalesWeeklyPlans?planId=' + _currentPlanId;
            }
        });

        // ── SalesVisit Modal (for logging visits) ──
        var _createOrEditVisitModal = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/SalesVisits/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SalesVisits/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditSalesVisitModal'
        });

        // ── SalesReminder Modal (for setting reminders on completed visits) ──
        var _reminderModal = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/SalesReminders/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SalesReminders/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditSalesReminderModal'
        });

        // ══════════════════════════════════════════
        // WEEK NAVIGATION
        // ══════════════════════════════════════════
        var weekStartPicker = flatpickr('#weekStartDatePicker', {
            dateFormat: 'Y-m-d',
            defaultDate: currentWeekStart,
            locale: abp.localization.currentLanguage.name === 'ar' ? 'ar' : 'default',
            onChange: function (selectedDates) {
                if (selectedDates.length > 0) {
                    currentWeekStart = new Date(selectedDates[0]);
                    currentWeekStart.setHours(0, 0, 0, 0);
                    weekStartPicker.setDate(currentWeekStart, false);
                    updateWeekLabel();
                    renderExecutionDayButtons();
                    var today = moment().format('YYYY-MM-DD');
                    selectExecutionDay(today);
                }
            }
        });

        function getMonday(d) {
            d = new Date(d);
            var day = d.getDay();
            var diff = d.getDate() - day + (day === 0 ? -6 : 1);
            return new Date(d.setDate(diff));
        }

        function updateWeekLabel() {
            var end = new Date(currentWeekStart);
            end.setDate(end.getDate() + 6);
            var startStr = moment(currentWeekStart).format('MMM DD, YYYY');
            var endStr = moment(end).format('MMM DD, YYYY');
            $('#weekRangeLabel').text(startStr + '  —  ' + endStr);
        }

        $('#prevWeekBtn').on('click', function () {
            currentWeekStart.setDate(currentWeekStart.getDate() - 7);
            updateWeekLabel();
            weekStartPicker.setDate(currentWeekStart, false);
            renderExecutionDayButtons();
            var today = moment().format('YYYY-MM-DD');
            selectExecutionDay(today);
        });

        $('#nextWeekBtn').on('click', function () {
            currentWeekStart.setDate(currentWeekStart.getDate() + 7);
            updateWeekLabel();
            weekStartPicker.setDate(currentWeekStart, false);
            renderExecutionDayButtons();
            var today = moment().format('YYYY-MM-DD');
            selectExecutionDay(today);
        });

        // ══════════════════════════════════════════
        // LOAD PLAN DATA
        // ══════════════════════════════════════════
        function loadPlanById(planId, preserveDate) {
            var dateToSelect = preserveDate && _selectedExecutionDay ? _selectedExecutionDay : null;
            _salesWeeklyPlansService.getPlanById(planId).done(function (result) {
                if (result && result.items) {
                    _weekItems = result.items;
                    _currentSalesTeamId = result.salesTeamId || null;
                    if (result.startDate) {
                        currentWeekStart = new Date(result.startDate);
                    }
                } else {
                    _weekItems = [];
                    _currentSalesTeamId = null;
                }
                updateWeekLabel();
                weekStartPicker.setDate(currentWeekStart, false);
                renderExecutionDayButtons();
                // Preserve selected date on refresh, otherwise default to today
                var day = dateToSelect || moment().format('YYYY-MM-DD');
                selectExecutionDay(day);
            }).fail(function () {
                _weekItems = [];
                updateWeekLabel();
                renderExecutionDayButtons();
                selectExecutionDay(dateToSelect || moment().format('YYYY-MM-DD'));
            });
        }

        // ══════════════════════════════════════════
        // DAY BUTTONS
        // ══════════════════════════════════════════
        function renderExecutionDayButtons() {
            var allDayNames = ['Sun', 'Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat'];
            var $btns = $('#executionDayButtons');
            $btns.empty();
            for (var d = 0; d < 7; d++) {
                var date = moment(currentWeekStart).add(d, 'days');
                var dateStr = date.format('YYYY-MM-DD');
                var isToday = date.isSame(moment(), 'day');
                var visitCount = getItemsForDate(dateStr).length;
                var cls = 'execution-day-btn' + (isToday ? ' active' : '') + (visitCount > 0 ? ' has-visits' : '');
                $btns.append(
                    '<div class="execution-day-wrapper" style="display:inline-block;text-align:center;vertical-align:top;">' +
                    '<button class="' + cls + '" data-date="' + dateStr + '" data-day-index="' + d + '">' +
                    date.format('ddd') + '<br><small>' + date.format('DD') + '</small>' +
                    (visitCount > 0 ? '<span class="day-visit-dot">\u2022</span>' : '') +
                    '</button>' +
                    '<a href="javascript:;" class="btn-daily-performance" data-date="' + dateStr + '" title="' + app.localize('DailyProgressDashboard') + '" style="display:block;font-size:11px;color:#341F97;margin-top:2px;text-decoration:none;">' +
                    '<i class="fas fa-chart-bar"></i>' +
                    '</a>' +
                    '</div>'
                );
            }
        }

        $(document).on('click', '.execution-day-btn', function () {
            $('.execution-day-btn').removeClass('active');
            $(this).addClass('active');
            selectExecutionDay($(this).data('date'));
        });

        $(document).on('click', '.btn-daily-performance', function (e) {
            e.stopPropagation();
            e.preventDefault();
            var dateStr = $(this).data('date');
            _dailyPerformanceModal.open({ date: dateStr, planId: _currentPlanId || '' });
        });

        function selectExecutionDay(dateStr) {
            _selectedExecutionDay = dateStr;
            $('#executionDayLabel').text(moment(dateStr).format('dddd, DD MMM YYYY'));
            // Hide route optimizer when switching days
            $('#routeOptimizerPanel').removeClass('active');
            $('#routeSummaryColumn').hide();
            renderExecutionChecklist(dateStr);
        }

        function getItemsForDate(dateStr) {
            return _weekItems.filter(function (item) {
                if (!item.plannedDate) return false;
                return moment(item.plannedDate).format('YYYY-MM-DD') === dateStr;
            });
        }

        // ══════════════════════════════════════════
        // EXECUTION CHECKLIST
        // ══════════════════════════════════════════
        function renderExecutionChecklist(dateStr) {
            var $list = $('#executionChecklist');
            $list.empty();

            var items = getItemsForDate(dateStr);

            if (items.length === 0) {
                $list.html(
                    '<div class="execution-empty">' +
                    '<i class="fa fa-calendar-day"></i>' +
                    app.localize('NoVisitsPlanned') +
                    '</div>'
                );
                updateExecutionProgress(0, 0, 0, 0);
                return;
            }

            var plannedTotal = 0, plannedCompleted = 0, unplannedTotal = 0, unplannedCompleted = 0;
            $.each(items, function (idx, item) {
                var isCompleted = item.isCompleted || false;
                var isUnplanned = item.isUnplanned || false;
                if (isUnplanned) { unplannedTotal++; if (isCompleted) unplannedCompleted++; }
                else { plannedTotal++; if (isCompleted) plannedCompleted++; }
                var companyName = item.companyName || '';
                var displayName = isUnplanned
                    ? (isCompleted && companyName ? companyName : app.localize('UnplannedVisit'))
                    : (companyName || app.localize('Visit'));
                var companyId = item.salesCompanyId || item.id;
                var timeStr = item.plannedTime ? moment(item.plannedTime).format('HH:mm') : '';
                var notes = item.notes || '';
                var itemId = item.id || 0;

                var itemClass = 'execution-item';
                if (isCompleted) itemClass += ' completed';
                if (isUnplanned) itemClass += ' unplanned';

                var statusClass = isCompleted ? (isUnplanned ? 'unplanned-done' : 'done') : (isUnplanned ? 'unplanned' : 'pending');
                var statusIcon = isCompleted ? 'fa-check' : (isUnplanned ? 'fa-random' : 'fa-clock');

                $list.append(
                    '<div class="' + itemClass + '" data-item-id="' + itemId + '" data-company-id="' + companyId + '">' +
                    '<div class="exec-status ' + statusClass + '">' +
                    '<i class="fa ' + statusIcon + '"></i></div>' +
                    '<div class="exec-info">' +
                    '<div class="exec-company">' + escapeHtml(displayName) +
                    (isUnplanned ? ' <span class="badge1 badge-warning" style="font-size:10px;padding:2px 6px;">' + app.localize('Unplanned') + '</span>' : '') +
                    '</div>' +
                    '<div class="exec-detail">' +
                    (timeStr ? '<i class="fa fa-clock mr-1"></i>' + timeStr + '&nbsp;&nbsp;' : '') +
                    (notes ? '<i class="fa fa-sticky-note mr-1"></i>' + escapeHtml(notes) : '') +
                    '</div></div>' +
                    '<div class="exec-actions d-flex align-items-center">' +
                    (isCompleted
                        ? '<span class="badge1 badge-success"><i class="fa fa-check mr-1"></i>' + app.localize('Completed') + '</span>' +
                          (!_isViewMode ? '<button class="btn btn-sm btn-outline-warning set-reminder-btn ml-2" data-visit-id="' + (item.salesVisitId || 0) + '" data-company-id="' + companyId + '" title="' + app.localize('SetReminder') + '"><i class="fas fa-bell"></i></button>' : '') + ' '
                        : (_isViewMode
                            ? '<span class="badge1 badge-warning"><i class="fa fa-clock mr-1"></i>' + app.localize('Pending') + '</span> '
                            : '<button class="btn btn-sm ' + (isUnplanned ? 'btn-warning' : 'btn-primary') + ' log-visit-btn mr-2" data-company-id="' + companyId + '" data-date="' + dateStr + '" data-item-id="' + itemId + '"' + (isUnplanned ? ' data-is-unplanned="true"' : '') + '>' +
                              '<i class="fa fa-pen mr-1"></i>' + app.localize('LogVisit') + '</button> ')) +
                    (isCompleted && !_isViewMode
                        ? '<button class="btn btn-sm btn-outline-primary edit-visit-btn ml-1" data-company-id="' + companyId + '" data-date="' + dateStr + '" data-item-id="' + itemId + '" data-sales-visit-id="' + (item.salesVisitId || 0) + '">' +
                          '<i class="fa fa-pen mr-1"></i>' + app.localize('Edit') + '</button>'
                        : '') +
                    '<button class="btn btn-sm btn-outline-secondary optimize-visit-btn ml-1" data-date="' + dateStr + '" title="' + app.localize('OptimizeRoute') + '" style="display:none;">' +
                    '<i class="fa fa-route"></i></button>' +
                    '</div></div>'
                );
            });

            updateExecutionProgress(plannedCompleted, plannedTotal, unplannedCompleted, unplannedTotal);
        }

        function updateExecutionProgress(plannedDone, plannedTotal, unplannedDone, unplannedTotal) {
            var total = plannedTotal + unplannedTotal;
            var plannedPct = total > 0 ? Math.round((plannedDone / total) * 100) : 0;
            var unplannedPct = total > 0 ? Math.round((unplannedDone / total) * 100) : 0;

            $('#executionProgressPlanned').css('width', plannedPct + '%');
            $('#executionProgressPlannedText').text(plannedPct > 8 ? plannedDone + '/' + plannedTotal : '');
            $('#executionProgressUnplanned').css('width', unplannedPct + '%');
            $('#executionProgressUnplannedText').text(unplannedPct > 8 ? unplannedDone + '/' + unplannedTotal : '');

            $('#plannedCountLabel').html('<i class="fa fa-circle text-success mr-1" style="font-size:8px;"></i>' + app.localize('Planned') + ': ' + plannedDone + '/' + plannedTotal);
            $('#unplannedCountLabel').html('<i class="fa fa-circle mr-1" style="font-size:8px; color:#ff9800;"></i>' + app.localize('Unplanned') + ': ' + unplannedDone + '/' + unplannedTotal);
        }

        function updateExecutionChecklist() {
            if (_selectedExecutionDay) {
                renderExecutionChecklist(_selectedExecutionDay);
            }
        }

        // ══════════════════════════════════════════
        // UNPLANNED VISIT
        // ══════════════════════════════════════════
        $('#addUnplannedVisitBtn').on('click', function () {
            var visitDate = _selectedExecutionDay || moment().format('YYYY-MM-DD');
            _pendingPlanItemId = null;
            _pendingVisitCard = null;
            _isEditingVisit = false;
            _createOrEditVisitModal.open({ visitDate: visitDate, isUnplanned: true });
        });

        // ══════════════════════════════════════════
        // LOG VISIT
        // ══════════════════════════════════════════
        $(document).on('click', '.log-visit-btn', function (e) {
            e.stopPropagation();
            var companyId = $(this).data('company-id');
            var visitDate = $(this).data('date');
            var itemId = $(this).data('item-id');
            var isUnplanned = $(this).data('is-unplanned') === true || $(this).data('is-unplanned') === 'true';
            _pendingPlanItemId = itemId;
            _pendingVisitCard = null;
            _isEditingVisit = false;
            if (isUnplanned) {
                _createOrEditVisitModal.open({ visitDate: visitDate, isUnplanned: true });
            } else {
                _createOrEditVisitModal.open({ salesCompanyId: companyId, visitDate: visitDate });
            }
        });

        // ══════════════════════════════════════════
        // EDIT COMPLETED VISIT
        // ══════════════════════════════════════════
        $(document).on('click', '.edit-visit-btn', function (e) {
            e.stopPropagation();
            var $btn = $(this);
            var companyId = $btn.data('company-id');
            var dateStr = $btn.data('date');
            var salesVisitId = parseInt($btn.data('sales-visit-id')) || 0;
            _pendingPlanItemId = null;
            _pendingVisitCard = null;
            _isEditingVisit = true;

            if (salesVisitId > 0) {
                // Direct open with the linked SalesVisit ID
                _createOrEditVisitModal.open({ id: salesVisitId });
            } else {
                // Fallback: lookup by company + date
                $btn.prop('disabled', true);
                _salesVisitsService.getVisitIdByCompanyAndDate(companyId, dateStr).done(function (visitId) {
                    if (visitId && visitId > 0) {
                        _createOrEditVisitModal.open({ id: visitId });
                    } else {
                        _createOrEditVisitModal.open({ salesCompanyId: companyId, visitDate: dateStr });
                    }
                }).always(function () {
                    $btn.prop('disabled', false);
                });
            }
        });

        // After saving a visit, mark the plan item as completed or add unplanned visit to plan
        abp.event.on('app.createOrEditSalesVisitModalSaved', function (data) {
            if (_isEditingVisit) {
                // Editing existing visit → just reload the plan, stay on same date
                loadPlanById(_currentPlanId, true);
            } else if (_pendingPlanItemId && _pendingPlanItemId > 0) {
                // Planned/unplanned visit → mark as completed with company info, then reload
                _salesWeeklyPlansService.markItemCompleted({
                    id: _pendingPlanItemId,
                    salesCompanyId: (data && data.salesCompanyId > 0) ? data.salesCompanyId : null
                }).done(function () {
                    loadPlanById(_currentPlanId, true);
                });
            } else if (data && data.salesCompanyId > 0 && data.visitDate && _currentPlanId) {
                // Unplanned visit with company → create a completed plan item and reload
                _salesWeeklyPlansService.addUnplannedVisitToPlan({
                    planId: _currentPlanId,
                    salesCompanyId: data.salesCompanyId,
                    plannedDate: data.visitDate + 'T00:00:00Z',
                    notes: '',
                    isCompleted: true
                }).done(function () {
                    loadPlanById(_currentPlanId, true);
                }).fail(function () {
                    loadPlanById(_currentPlanId, true);
                });
            } else if (data && data.visitDate && _currentPlanId) {
                // Unplanned visit without company → still add as completed
                _salesWeeklyPlansService.addUnplannedVisitToPlan({
                    planId: _currentPlanId,
                    salesCompanyId: data.salesCompanyId || null,
                    plannedDate: data.visitDate + 'T00:00:00Z',
                    notes: '',
                    isCompleted: true
                }).done(function () {
                    loadPlanById(_currentPlanId, true);
                }).fail(function () {
                    loadPlanById(_currentPlanId, true);
                });
            } else {
                // Fallback: just reload the plan
                loadPlanById(_currentPlanId, true);
            }
            _pendingPlanItemId = null;
            _pendingVisitCard = null;
            _isEditingVisit = false;
        });

        // ══════════════════════════════════════════
        // ROUTE OPTIMIZER
        // ══════════════════════════════════════════
        var routeMap = null;
        var routingControl = null;
        var _optimizedWaypoints = [];
        var _currentRouteDate = null;

        if (typeof L !== 'undefined') {
            delete L.Icon.Default.prototype._getIconUrl;
            L.Icon.Default.mergeOptions({
                iconRetinaUrl: abp.appPath + 'lib/leaflet/images/marker-icon-2x.png',
                iconUrl: abp.appPath + 'lib/leaflet/images/marker-icon.png',
                shadowUrl: abp.appPath + 'lib/leaflet/images/marker-shadow.png'
            });
        }

        // ── Auto-detect location on load ──
        detectCurrentLocation();

        function detectCurrentLocation() {
            if (!navigator.geolocation) return;
            navigator.geolocation.getCurrentPosition(function (pos) {
                reverseGeocode(pos.coords.latitude, pos.coords.longitude, function (address) {
                    if (address) {
                        $('#routeStartPoint').val(address);
                    }
                });
            }, function () {
                // Geolocation denied/failed — leave start point empty
            }, { timeout: 5000 });
        }

        $('#btnDetectLocation').on('click', function () {
            var $btn = $(this);
            $btn.html('<i class="fa fa-spinner fa-spin"></i>');
            if (!navigator.geolocation) {
                abp.notify.warn('Geolocation not supported');
                $btn.html('<i class="fa fa-crosshairs"></i> ' + app.localize('DetectMyLocation'));
                return;
            }
            navigator.geolocation.getCurrentPosition(function (pos) {
                reverseGeocode(pos.coords.latitude, pos.coords.longitude, function (address) {
                    if (address) {
                        $('#routeStartPoint').val(address);
                        abp.notify.success(app.localize('LocationDetected'));
                    } else {
                        $('#routeStartPoint').val(pos.coords.latitude.toFixed(6) + ', ' + pos.coords.longitude.toFixed(6));
                    }
                    $btn.html('<i class="fa fa-crosshairs"></i> ' + app.localize('DetectMyLocation'));
                });
            }, function () {
                abp.notify.warn(app.localize('LocationDetectionFailed'));
                $btn.html('<i class="fa fa-crosshairs"></i> ' + app.localize('DetectMyLocation'));
            }, { timeout: 8000 });
        });

        function reverseGeocode(lat, lng, callback) {
            $.ajax({
                url: 'https://nominatim.openstreetmap.org/reverse',
                data: { lat: lat, lon: lng, format: 'json', addressdetails: 1 },
                dataType: 'json', timeout: 5000
            }).done(function (result) {
                callback(result && result.display_name ? result.display_name : null);
            }).fail(function () { callback(null); });
        }

        // ── Address/place autocomplete for start/end inputs (Photon API — finds businesses + addresses) ──
        var _acTimer = null;
        function setupAutocomplete(inputId, resultsId) {
            var $input = $('#' + inputId);

            $input.on('input', function () {
                var query = $(this).val().trim();
                var $results = $('#' + resultsId);
                // Clear stored coords when user types (they changed the text)
                $input.removeData('lat').removeData('lng');
                if (query.length < 3) { $results.hide().empty(); return; }
                clearTimeout(_acTimer);
                _acTimer = setTimeout(function () {
                    $.ajax({
                        url: 'https://photon.komoot.io/api/',
                        data: { q: query, limit: 5 },
                        dataType: 'json', timeout: 5000
                    }).done(function (data) {
                        $results.empty();
                        if (data && data.features && data.features.length > 0) {
                            $.each(data.features, function (i, f) {
                                var props = f.properties || {};
                                var coords = f.geometry ? f.geometry.coordinates : null;
                                var name = props.name || '';
                                var parts = [];
                                if (props.street) parts.push(props.street);
                                if (props.city) parts.push(props.city);
                                if (props.state) parts.push(props.state);
                                if (props.country) parts.push(props.country);
                                var detail = parts.join(', ');
                                var display = name ? (name + (detail ? ', ' + detail : '')) : detail;

                                $results.append(
                                    '<div class="ac-item" data-display="' + escapeHtml(display) + '"' +
                                    (coords ? ' data-lat="' + coords[1] + '" data-lng="' + coords[0] + '"' : '') + '>' +
                                    '<i class="fa fa-map-marker-alt mr-1" style="color:#341F97;"></i> ' +
                                    '<strong>' + escapeHtml(name) + '</strong>' +
                                    (detail ? ' <span style="font-size:11px;color:#777;">' + escapeHtml(detail) + '</span>' : '') +
                                    '</div>'
                                );
                            });
                            $results.show();
                        } else {
                            $results.hide();
                        }
                    });
                }, 350);
            });

            $(document).on('click', '#' + resultsId + ' .ac-item', function () {
                var display = $(this).data('display');
                var lat = $(this).data('lat');
                var lng = $(this).data('lng');
                $input.val(display);
                // Store coordinates so we skip re-geocoding later
                if (lat && lng) {
                    $input.data('lat', lat).data('lng', lng);
                }
                $('#' + resultsId).hide().empty();
            });

            $input.on('blur', function () {
                setTimeout(function () { $('#' + resultsId).hide(); }, 200);
            });
        }

        setupAutocomplete('routeStartPoint', 'startPointResults');
        setupAutocomplete('routeEndPoint', 'endPointResults');

        // Optimize route button on day header
        $(document).on('click', '.day-optimize-btn', function (e) {
            e.stopPropagation();
            var dateStr = $(this).data('date');
            openRouteOptimizer(dateStr);
        });

        // Optimize Route button (header) — uses currently selected day
        $('#optimizeRouteBtn').on('click', function () {
            if (_selectedExecutionDay) {
                openRouteOptimizer(_selectedExecutionDay);
            }
        });

        // Optimize route button on each checklist item (hidden but kept for future use)
        $(document).on('click', '.optimize-visit-btn', function (e) {
            e.stopPropagation();
            var dateStr = $(this).data('date');
            openRouteOptimizer(dateStr);
        });

        $('#closeRoutePanel').on('click', function () {
            $('#routeOptimizerPanel').removeClass('active');
            if (routingControl && routeMap) {
                routeMap.removeControl(routingControl);
                routingControl = null;
            }
        });

        $('#reOptimizeBtn').on('click', function () {
            if (_currentRouteDate) { optimizeRoute(_currentRouteDate); }
        });

        function openRouteOptimizer(dateStr) {
            _currentRouteDate = dateStr;
            $('#routeDayLabel').text(moment(dateStr).format('dddd, DD MMM YYYY'));
            $('#routeOptimizerPanel').addClass('active');
            setTimeout(function () { initRouteMap(); optimizeRoute(dateStr); }, 200);
        }

        function initRouteMap() {
            if (routeMap) { routeMap.invalidateSize(); return; }
            var isArabic = abp.localization.currentLanguage.name === 'ar';
            routeMap = L.map('routeMap', { attributionControl: false }).setView([26.0667, 50.5577], 12);
            var tileUrl = isArabic
                ? 'https://mt{s}.google.com/vt/lyrs=m&x={x}&y={y}&z={z}&hl=ar'
                : 'https://mt{s}.google.com/vt/lyrs=m&x={x}&y={y}&z={z}&hl=en';
            L.tileLayer(tileUrl, {
                subdomains: '0123', maxZoom: 20
            }).addTo(routeMap);
        }

        function optimizeRoute(dateStr) {
            var items = getItemsForDate(dateStr);
            var stops = [];
            $.each(items, function (i, item) {
                stops.push({
                    companyId: item.salesCompanyId || item.id,
                    name: item.companyName || '',
                    time: item.plannedTime ? moment(item.plannedTime).format('HH:mm') : ''
                });
            });

            if (stops.length === 0) { abp.message.warn(app.localize('NoVisitsForThisDay')); return; }

            $('#routeLoading').show();
            $('#routeStopsList').html('');
            $('#routeSummary').hide();
            $('#routeActions').hide();

            var companyIds = stops.map(function (s) { return s.companyId; });
            getCompanyCoordinates(companyIds, function (coordMap) {
                var waypoints = [];
                var validStops = [];
                var $startInput = $('#routeStartPoint');
                var startAddress = $startInput.val() || 'Bahrain Bay, Manama';
                var returnToStart = $('#returnToStart').is(':checked');

                // Use stored coords from autocomplete if available, otherwise geocode
                var storedStartLat = $startInput.data('lat');
                var storedStartLng = $startInput.data('lng');

                function proceedWithStart(startLatLng) {
                    if (!startLatLng) { startLatLng = [26.0667, 50.5577]; }
                    waypoints.push({ lat: startLatLng[0], lng: startLatLng[1], name: startAddress, isStart: true });

                    $.each(stops, function (i, stop) {
                        var coord = coordMap[stop.companyId];
                        if (coord && coord.lat && coord.lng) {
                            waypoints.push({ lat: coord.lat, lng: coord.lng, name: stop.name, time: stop.time, companyId: stop.companyId });
                            validStops.push(stop);
                        }
                    });

                    if (validStops.length === 0) {
                        $('#routeLoading').hide();
                        $('#routeStopsList').html('<div class="text-center text-muted p-4" style="font-size:12px;">' + app.localize('NoCompaniesWithCoordinates') + '</div>');
                        return;
                    }

                    if (returnToStart) {
                        // Fixed start & end (same point) → OSRM Trip optimizes middle stops
                        waypoints.push({ lat: startLatLng[0], lng: startLatLng[1], name: startAddress, isEnd: true });
                        callOsrmTrip(waypoints);
                    } else {
                        var $endInput = $('#routeEndPoint');
                        var endAddress = $endInput.val();
                        if (endAddress) {
                            // Fixed start & end → OSRM Trip optimizes middle stops
                            var storedEndLat = $endInput.data('lat');
                            var storedEndLng = $endInput.data('lng');
                            if (storedEndLat && storedEndLng) {
                                waypoints.push({ lat: storedEndLat, lng: storedEndLng, name: endAddress, isEnd: true });
                                callOsrmTrip(waypoints);
                            } else {
                                geocodeAddress(endAddress, function (endLatLng) {
                                    if (endLatLng) { waypoints.push({ lat: endLatLng[0], lng: endLatLng[1], name: endAddress, isEnd: true }); }
                                    callOsrmTrip(waypoints);
                                });
                            }
                            return;
                        }
                        // No end point → nearest-neighbor from start, then route in that order
                        var sorted = nearestNeighborSort(waypoints);
                        drawDirectRoute(sorted);
                    }
                }

                if (storedStartLat && storedStartLng) {
                    proceedWithStart([storedStartLat, storedStartLng]);
                } else {
                    geocodeAddress(startAddress, proceedWithStart);
                }
            });
        }

        function getCompanyCoordinates(companyIds, callback) {
            var coordMap = {};
            if (!companyIds || companyIds.length === 0) { callback(coordMap); return; }

            _salesWeeklyPlansService.getCompaniesByIds(companyIds).done(function (companies) {
                if (!companies || !Array.isArray(companies)) { callback(coordMap); return; }

                var needGeocode = [];
                $.each(companies, function (i, c) {
                    if (c.latitude && c.longitude) {
                        coordMap[c.id] = { lat: c.latitude, lng: c.longitude };
                    } else if (c.address) {
                        needGeocode.push(c);
                    }
                });

                // Geocode companies that have address but no lat/lng
                if (needGeocode.length === 0) { callback(coordMap); return; }

                var geocoded = 0;
                $.each(needGeocode, function (i, c) {
                    geocodeAddress(c.address, function (latlng) {
                        if (latlng) {
                            coordMap[c.id] = { lat: latlng[0], lng: latlng[1] };
                        }
                        geocoded++;
                        if (geocoded === needGeocode.length) { callback(coordMap); }
                    });
                });
            }).fail(function () { callback(coordMap); });
        }

        function geocodeAddress(address, callback) {
            // Try Nominatim first (best for addresses — no country restriction)
            $.ajax({
                url: 'https://nominatim.openstreetmap.org/search',
                data: { q: address, format: 'json', limit: 1 },
                dataType: 'json', timeout: 5000
            }).done(function (results) {
                if (results && results.length > 0) {
                    callback([parseFloat(results[0].lat), parseFloat(results[0].lon)]);
                } else {
                    // Fallback: Photon API (better for business/POI names)
                    $.ajax({
                        url: 'https://photon.komoot.io/api/',
                        data: { q: address, limit: 1 },
                        dataType: 'json', timeout: 5000
                    }).done(function (data) {
                        if (data && data.features && data.features.length > 0) {
                            var coords = data.features[0].geometry.coordinates;
                            callback([coords[1], coords[0]]); // [lat, lng]
                        } else {
                            callback(null);
                        }
                    }).fail(function () { callback(null); });
                }
            }).fail(function () { callback(null); });
        }

        function callOsrmTrip(waypoints) {
            if (waypoints.length < 3) { drawDirectRoute(waypoints); return; }
            var coords = waypoints.map(function (w) { return w.lng + ',' + w.lat; }).join(';');
            var osrmUrl = 'https://router.project-osrm.org/trip/v1/driving/' + coords +
                '?source=first&destination=last&roundtrip=false&overview=full&geometries=geojson&steps=true';

            $.ajax({ url: osrmUrl, dataType: 'json', timeout: 15000 }).done(function (data) {
                if (data.code === 'Ok' && data.trips && data.trips.length > 0) {
                    var trip = data.trips[0];
                    // OSRM waypoints[i].waypoint_index = position of input waypoint i in the optimized trip
                    // Build orderedWaypoints sorted by trip position (waypoint_index)
                    var orderedWaypoints = new Array(waypoints.length);
                    $.each(data.waypoints, function (inputIdx, wp) {
                        orderedWaypoints[wp.waypoint_index] = waypoints[inputIdx];
                    });
                    _optimizedWaypoints = orderedWaypoints;
                    displayRoute(orderedWaypoints, trip);
                } else {
                    // OSRM Trip failed — use nearest-neighbor fallback
                    var sorted = nearestNeighborSort(waypoints);
                    drawDirectRoute(sorted);
                }
            }).fail(function () {
                // Network failure — use nearest-neighbor fallback
                var sorted = nearestNeighborSort(waypoints);
                drawDirectRoute(sorted);
            });
        }

        // Nearest-neighbor sort: starting from first waypoint, always visit the closest unvisited next
        function nearestNeighborSort(waypoints) {
            if (waypoints.length <= 2) return waypoints;
            var start = waypoints[0];
            var end = waypoints[waypoints.length - 1];
            var middle = waypoints.slice(1, waypoints.length - 1);
            var hasEnd = end.isEnd;

            // If no explicit end point, include last item in middle pool
            if (!hasEnd) {
                middle = waypoints.slice(1);
                end = null;
            }

            var sorted = [start];
            var remaining = middle.slice();
            var current = start;

            while (remaining.length > 0) {
                var nearestIdx = 0;
                var nearestDist = haversineDistance(current.lat, current.lng, remaining[0].lat, remaining[0].lng);
                for (var i = 1; i < remaining.length; i++) {
                    var d = haversineDistance(current.lat, current.lng, remaining[i].lat, remaining[i].lng);
                    if (d < nearestDist) {
                        nearestDist = d;
                        nearestIdx = i;
                    }
                }
                current = remaining.splice(nearestIdx, 1)[0];
                sorted.push(current);
            }

            if (hasEnd && end) { sorted.push(end); }
            return sorted;
        }

        // Haversine distance in km between two lat/lng points
        function haversineDistance(lat1, lng1, lat2, lng2) {
            var R = 6371;
            var dLat = (lat2 - lat1) * Math.PI / 180;
            var dLng = (lng2 - lng1) * Math.PI / 180;
            var a = Math.sin(dLat / 2) * Math.sin(dLat / 2) +
                Math.cos(lat1 * Math.PI / 180) * Math.cos(lat2 * Math.PI / 180) *
                Math.sin(dLng / 2) * Math.sin(dLng / 2);
            return R * 2 * Math.atan2(Math.sqrt(a), Math.sqrt(1 - a));
        }

        function drawDirectRoute(waypoints) { _optimizedWaypoints = waypoints; displayRouteWithLRM(waypoints); }

        function displayRoute(waypoints, tripData) {
            if (routingControl) { routeMap.removeControl(routingControl); routingControl = null; }
            routeMap.eachLayer(function (layer) { if (!(layer instanceof L.TileLayer)) { routeMap.removeLayer(layer); } });
            if (tripData.geometry && tripData.geometry.coordinates) {
                var latlngs = tripData.geometry.coordinates.map(function (c) { return [c[1], c[0]]; });
                L.polyline(latlngs, { color: '#341F97', weight: 5, opacity: 0.8 }).addTo(routeMap);
                routeMap.fitBounds(L.latLngBounds(latlngs), { padding: [30, 30] });
            }
            $.each(waypoints, function (i, wp) {
                var icon = createNumberedIcon(i, wp.isStart, wp.isEnd);
                L.marker([wp.lat, wp.lng], { icon: icon }).bindPopup('<b>' + (i + 1) + '. ' + escapeHtml(wp.name) + '</b>').addTo(routeMap);
            });
            renderRouteStops(waypoints, tripData);
            $('#routeLoading').hide();
        }

        function displayRouteWithLRM(waypoints) {
            if (routingControl) { routeMap.removeControl(routingControl); }
            routeMap.eachLayer(function (layer) { if (!(layer instanceof L.TileLayer)) { routeMap.removeLayer(layer); } });
            var lrmWaypoints = waypoints.map(function (w) { return L.latLng(w.lat, w.lng); });
            routingControl = L.Routing.control({
                waypoints: lrmWaypoints,
                router: L.Routing.osrmv1({ serviceUrl: 'https://router.project-osrm.org/route/v1' }),
                lineOptions: { styles: [{ color: '#341F97', weight: 5, opacity: 0.8 }] },
                show: false, addWaypoints: false, fitSelectedRoutes: true,
                createMarker: function (i, wp) {
                    var point = waypoints[i];
                    var icon = createNumberedIcon(i, point ? point.isStart : false, point ? point.isEnd : false);
                    return L.marker(wp.latLng, { icon: icon }).bindPopup('<b>' + (i + 1) + '. ' + escapeHtml(point ? point.name : '') + '</b>');
                }
            }).addTo(routeMap);
            routingControl.on('routesfound', function (e) { renderRouteStopsFromLRM(waypoints, e.routes[0]); $('#routeLoading').hide(); });
            routingControl.on('routingerror', function () { $('#routeLoading').hide(); $('#routeStopsList').html('<div class="text-center text-danger p-3" style="font-size:12px;">' + app.localize('RouteCalculationFailed') + '</div>'); });
        }

        function createNumberedIcon(index, isStart, isEnd) {
            var color = isStart ? '#28a745' : (isEnd ? '#dc3545' : '#341F97');
            var label = isStart ? 'S' : (isEnd ? 'E' : (index).toString());
            return L.divIcon({
                className: 'custom-route-marker',
                html: '<div style="background:' + color + '; color:white; width:28px; height:28px; border-radius:50%; display:flex; align-items:center; justify-content:center; font-weight:700; font-size:12px; border:2px solid white; box-shadow:0 2px 6px rgba(0,0,0,0.3);">' + label + '</div>',
                iconSize: [28, 28], iconAnchor: [14, 14], popupAnchor: [0, -14]
            });
        }

        function renderRouteStops(waypoints, tripData) {
            var $list = $('#routeStopsList'); $list.empty();
            var totalDistance = 0, totalDuration = 0, legs = tripData.legs || [];
            $.each(waypoints, function (i, wp) {
                var distText = '', durText = '';
                if (i > 0 && legs[i - 1]) {
                    var legDist = (legs[i - 1].distance / 1000).toFixed(1); var legDur = Math.round(legs[i - 1].duration / 60);
                    totalDistance += legs[i - 1].distance; totalDuration += legs[i - 1].duration;
                    distText = legDist + ' km'; durText = legDur + ' min';
                }
                var numClass = wp.isStart ? 'start' : (wp.isEnd ? 'end' : '');
                $list.append('<div class="route-stop-item"><div class="route-stop-number ' + numClass + '">' + (wp.isStart ? 'S' : (wp.isEnd ? 'E' : i)) + '</div><div class="route-stop-info"><div class="stop-name">' + escapeHtml(wp.name) + '</div>' + (wp.time ? '<div class="stop-detail"><i class="fa fa-clock"></i> ' + wp.time + '</div>' : '') + '</div>' + (distText ? '<div class="route-stop-distance">' + distText + '<br/>' + durText + '</div>' : '') + '</div>');
            });
            $('#totalDistance').text((totalDistance / 1000).toFixed(1)); $('#totalDuration').text(Math.round(totalDuration / 60));
            $('#totalStops').text(waypoints.length - 2); $('#routeSummary').show(); $('#routeActions').show();
            showRouteSummaryCard(waypoints, totalDistance / 1000, Math.round(totalDuration / 60));
            notifyManagerRouteOptimized();
        }

        function renderRouteStopsFromLRM(waypoints, route) {
            var $list = $('#routeStopsList'); $list.empty();
            $.each(waypoints, function (i, wp) {
                var numClass = wp.isStart ? 'start' : (wp.isEnd ? 'end' : '');
                $list.append('<div class="route-stop-item"><div class="route-stop-number ' + numClass + '">' + (wp.isStart ? 'S' : (wp.isEnd ? 'E' : i)) + '</div><div class="route-stop-info"><div class="stop-name">' + escapeHtml(wp.name) + '</div>' + (wp.time ? '<div class="stop-detail"><i class="fa fa-clock"></i> ' + wp.time + '</div>' : '') + '</div></div>');
            });
            $('#totalDistance').text((route.summary.totalDistance / 1000).toFixed(1)); $('#totalDuration').text(Math.round(route.summary.totalTime / 60));
            $('#totalStops').text(waypoints.length - 2); $('#routeSummary').show(); $('#routeActions').show();
            showRouteSummaryCard(waypoints, route.summary.totalDistance / 1000, Math.round(route.summary.totalTime / 60));
            notifyManagerRouteOptimized();
        }

        function notifyManagerRouteOptimized() {
            if (!_currentSalesTeamId) return;
            _salesWeeklyPlansService.notifyManagerRouteOptimized({
                salesTeamId: _currentSalesTeamId,
                dayLabel: $('#routeDayLabel').text(),
                routeText: buildShareText(),
                googleMapsUrl: buildGoogleMapsUrl(),
                totalDistanceKm: parseFloat($('#totalDistance').text()) || 0,
                totalDurationMin: parseInt($('#totalDuration').text()) || 0,
                totalStops: parseInt($('#totalStops').text()) || 0
            });
        }

        // ══════════════════════════════════════════
        // SHARE FUNCTIONS
        // ══════════════════════════════════════════
        function buildGoogleMapsUrl() {
            if (_optimizedWaypoints.length < 2) return '';
            var start = _optimizedWaypoints[0]; var end = _optimizedWaypoints[_optimizedWaypoints.length - 1];
            var stops = _optimizedWaypoints.slice(1, -1);
            var url = 'https://www.google.com/maps/dir/?api=1&origin=' + start.lat + ',' + start.lng + '&destination=' + end.lat + ',' + end.lng + '&travelmode=driving';
            if (stops.length > 0) { url += '&waypoints=' + stops.map(function (s) { return s.lat + ',' + s.lng; }).join('|'); }
            return url;
        }

        function buildShareText() {
            var dayLabel = $('#routeDayLabel').text();
            var text = '\ud83d\udccd *Sales Visit Route - ' + dayLabel + '*\n\n';
            $.each(_optimizedWaypoints, function (i, wp) {
                if (wp.isStart) { text += '\ud83d\udfe2 Start: ' + wp.name + '\n'; }
                else if (wp.isEnd) { text += '\ud83d\udd34 End: ' + wp.name + '\n'; }
                else { text += '\ud83d\udccc ' + i + '. ' + wp.name + (wp.time ? ' (' + wp.time + ')' : '') + '\n'; }
            });
            text += '\n\ud83d\udccf Total: ' + $('#totalDistance').text() + ' km | \u23f1 ' + $('#totalDuration').text() + ' min';
            text += '\n\n\ud83d\uddfa\ufe0f Open in Google Maps:\n' + buildGoogleMapsUrl();
            return text;
        }

        $('#shareWhatsApp').on('click', function () { window.open('https://wa.me/?text=' + encodeURIComponent(buildShareText()), '_blank'); });
        $('#shareEmail').on('click', function () { window.location.href = 'mailto:?subject=' + encodeURIComponent('Sales Visit Route - ' + $('#routeDayLabel').text()) + '&body=' + encodeURIComponent(buildShareText()); });
        $('#openGoogleMaps').on('click', function () { var url = buildGoogleMapsUrl(); if (url) { window.open(url, '_blank'); } });

        // ══════════════════════════════════════════
        // SET REMINDER ON COMPLETED VISIT
        // ══════════════════════════════════════════
        var _reminderTypeMap = { 1: app.localize('FollowUp'), 2: app.localize('NextMeeting'), 3: app.localize('CallBack'), 4: app.localize('Proposal'), 5: app.localize('General') };
        var _reminderTypeIcons = { 1: 'fa-phone-alt', 2: 'fa-calendar-check', 3: 'fa-phone', 4: 'fa-file-invoice', 5: 'fa-bell' };
        var _priorityMap = {
            1: { label: app.localize('Low'), cls: 'badge-secondary' },
            2: { label: app.localize('Medium'), cls: 'badge-info' },
            3: { label: app.localize('High'), cls: 'badge-warning' },
            4: { label: app.localize('Urgent'), cls: 'badge-danger' }
        };

        function buildReminderPopoverHtml(reminders, visitId, companyId) {
            var html = '<div class="reminder-popover">';
            html += '<div class="reminder-popover-header">';
            html += '<strong>' + app.localize('Reminders') + ' (' + reminders.length + ')</strong>';
            html += '<button class="btn btn-sm btn-primary add-reminder-btn" data-visit-id="' + visitId + '" data-company-id="' + companyId + '"><i class="fas fa-plus mr-1"></i>' + app.localize('AddReminder') + '</button>';
            html += '</div>';
            html += '<div class="reminder-popover-list">';
            for (var i = 0; i < reminders.length; i++) {
                var r = reminders[i];
                var typeLabel = _reminderTypeMap[r.reminderType] || app.localize('General');
                var typeIcon = _reminderTypeIcons[r.reminderType] || 'fa-bell';
                var priority = _priorityMap[r.priority] || _priorityMap[1];
                var dateStr = moment(r.reminderDate).format('DD MMM YYYY');
                var msg = r.message ? (r.message.length > 40 ? r.message.substring(0, 40) + '...' : r.message) : '';
                html += '<div class="reminder-popover-item">';
                html += '<div class="reminder-type-icon"><i class="fas ' + typeIcon + '" style="color:#341F97;"></i></div>';
                html += '<div class="reminder-info" style="flex:1;min-width:0;">';
                html += '<div><strong>' + typeLabel + '</strong> <span class="badge ' + priority.cls + '">' + priority.label + '</span></div>';
                html += '<div class="text-muted small">' + dateStr + '</div>';
                if (msg) html += '<div class="text-muted small text-truncate">' + msg + '</div>';
                html += '</div>';
                html += '<button class="btn btn-sm btn-link edit-reminder-btn p-0" data-id="' + r.id + '" title="Edit"><i class="fas fa-pen"></i></button>';
                html += '</div>';
            }
            html += '</div></div>';
            return html;
        }

        function showReminderPopover($btn, visitId, companyId) {
            // Close any existing popovers
            $('.set-reminder-btn').not($btn).popover('dispose');

            _salesRemindersService.getRemindersByVisitId(visitId).done(function (reminders) {
                if (!reminders || reminders.length === 0) {
                    // No reminders — open create modal directly
                    _reminderModal.open({ salesVisitId: visitId, salesCompanyId: companyId, salesWeeklyPlanId: _currentPlanId });
                    return;
                }

                var content = buildReminderPopoverHtml(reminders, visitId, companyId);

                $btn.popover('dispose');
                $btn.popover({
                    html: true,
                    content: content,
                    placement: 'left',
                    trigger: 'manual',
                    container: 'body',
                    template: '<div class="popover reminder-popover-container" role="tooltip"><div class="arrow"></div><div class="popover-body p-0"></div></div>'
                });
                $btn.popover('show');

                // Update badge
                $btn.find('.reminder-badge').remove();
                $btn.append('<span class="badge badge-danger reminder-badge">' + reminders.length + '</span>');
            });
        }

        $(document).on('click', '.set-reminder-btn', function (e) {
            e.stopPropagation();
            var $btn = $(this);
            var visitId = $btn.data('visit-id');
            var companyId = $btn.data('company-id');

            // Toggle popover if already open
            if ($btn.data('bs.popover') && $btn.attr('aria-describedby')) {
                $btn.popover('dispose');
                return;
            }

            showReminderPopover($btn, visitId, companyId);
        });

        // Close popover when clicking outside
        $(document).on('click', function (e) {
            if (!$(e.target).closest('.popover, .set-reminder-btn').length) {
                $('.set-reminder-btn').popover('dispose');
            }
        });

        // Edit reminder from popover
        $(document).on('click', '.edit-reminder-btn', function (e) {
            e.stopPropagation();
            var reminderId = $(this).data('id');
            $('.set-reminder-btn').popover('dispose');
            _reminderModal.open({ id: reminderId });
        });

        // Add new reminder from popover
        $(document).on('click', '.add-reminder-btn', function (e) {
            e.stopPropagation();
            var visitId = $(this).data('visit-id');
            var companyId = $(this).data('company-id');
            $('.set-reminder-btn').popover('dispose');
            _reminderModal.open({ salesVisitId: visitId, salesCompanyId: companyId, salesWeeklyPlanId: _currentPlanId });
        });

        // Refresh popover after modal save
        abp.event.on('app.createOrEditSalesReminderModalSaved', function () {
            // Refresh the execution checklist to update badge counts
            if (_selectedExecutionDay) {
                renderExecutionChecklist(_selectedExecutionDay);
            }
        });

        // ══════════════════════════════════════════
        // ROUTE SUMMARY CARD (side-by-side)
        // ══════════════════════════════════════════
        function showRouteSummaryCard(waypoints, totalDistKm, totalDurMin) {
            // Switch to col-8 / col-4 layout
            $('#checklistColumn').removeClass('col-lg-12').addClass('col-lg-8');
            $('#routeSummaryColumn').show();

            // Day label
            $('#rscDay').text(moment(_currentRouteDate).format('dddd, DD MMM YYYY'));

            // Stats line
            var stopsCount = waypoints.length - 2; // exclude start and end
            if (stopsCount < 0) stopsCount = 0;
            $('#rscStats').html(stopsCount + ' ' + app.localize('Stops') + ' &bull; ' + totalDistKm.toFixed(1) + ' km &bull; ' + totalDurMin + ' min');

            // Stops list
            var $stops = $('#rscStops');
            $stops.empty();
            $.each(waypoints, function (i, wp) {
                var icon, iconColor;
                if (wp.isStart) { icon = '\ud83d\udfe2'; iconColor = '#28a745'; }
                else if (wp.isEnd) { icon = '\ud83d\udd34'; iconColor = '#dc3545'; }
                else { icon = '\ud83d\udccc'; iconColor = '#341F97'; }

                var label = wp.isStart ? 'Start: ' : (wp.isEnd ? 'End: ' : i + '. ');
                var timeLabel = wp.time ? ' (' + wp.time + ')' : '';

                $stops.append(
                    '<div class="rsc-stop-item">' +
                    '<span class="rsc-stop-icon">' + icon + '</span>' +
                    '<span>' + label + escapeHtml(wp.name) + timeLabel + '</span>' +
                    '</div>'
                );
            });

            // Total
            $('#rscTotal').html('<i class="fa fa-road mr-1"></i>' + totalDistKm.toFixed(1) + ' km &nbsp;|&nbsp; <i class="fa fa-clock mr-1"></i>' + totalDurMin + ' min');
        }

        $('#closeRouteSummary').on('click', function () {
            $('#routeSummaryColumn').hide();
            $('#checklistColumn').removeClass('col-lg-8').addClass('col-lg-12');
        });

        // Route summary card share buttons
        $('#rscWhatsApp').on('click', function () { window.open('https://wa.me/?text=' + encodeURIComponent(buildShareText()), '_blank'); });
        $('#rscEmail').on('click', function () { window.location.href = 'mailto:?subject=' + encodeURIComponent('Sales Visit Route - ' + $('#rscDay').text()) + '&body=' + encodeURIComponent(buildShareText()); });
        $('#rscGMaps').on('click', function () { var url = buildGoogleMapsUrl(); if (url) { window.open(url, '_blank'); } });

        // ══════════════════════════════════════════
        // UTILITIES
        // ══════════════════════════════════════════
        function escapeHtml(text) {
            if (!text) return '';
            return text.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;')
                .replace(/"/g, '&quot;').replace(/'/g, '&#039;');
        }

        // ══════════════════════════════════════════
        // INITIAL LOAD
        // ══════════════════════════════════════════
        // Page starts with plans DataTable; execution loads on Execute/View click
    });
})();
