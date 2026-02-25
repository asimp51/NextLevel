(function ($) {
    app.modals.CreateOrEditSalesVisitModal = function () {

        var _salesVisitsService = abp.services.app.salesVisits;

        var _modalManager;
        var _$salesVisitInformationForm = null;
        var _notesLog = []; // JSON notes array
        var _actionsLog = []; // JSON actions array

		        var _SalesVisituserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/SalesVisits/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SalesVisits/_SalesVisitUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });        var _SalesVisitsalesCompanyLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/SalesVisits/SalesCompanyLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SalesVisits/_SalesVisitSalesCompanyLookupTableModal.js',
            modalClass: 'SalesCompanyLookupTableModal'
        });
        var _createSalesCompanyModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/SalesCompanies/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SalesCompanies/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditSalesCompanyModal'
        });

        function parseNotesJson(raw) {
            if (!raw) return [];
            try {
                var parsed = JSON.parse(raw);
                if (Array.isArray(parsed)) return parsed;
            } catch (e) {
                // Backward compatibility: plain text → wrap in first entry
                if (raw.trim().length > 0) {
                    return [{ text: raw, userId: null, userName: 'System', dateTime: null }];
                }
            }
            return [];
        }

        function renderNotesTimeline(notes) {
            var $timeline = $('#notesTimeline');
            $timeline.empty();
            if (!notes || notes.length === 0) return;

            for (var i = notes.length - 1; i >= 0; i--) {
                var entry = notes[i];
                var avatarUrl = entry.userId
                    ? '/Profile/GetProfilePictureByUser?userId=' + entry.userId
                    : '/Common/Images/default-profile-picture.png';
                var dateStr = entry.dateTime
                    ? new Date(entry.dateTime).toLocaleString()
                    : '';
                var userName = entry.userName || 'Unknown';
                var noteText = $('<span/>').text(entry.text || '').html();

                var html = '<div style="display:flex; align-items:flex-start; gap:10px; padding:8px 0; border-bottom:1px solid #eee;">' +
                    '<img src="' + avatarUrl + '" alt="" style="width:32px; height:32px; border-radius:50%; object-fit:cover; border:1px solid #ddd; flex-shrink:0;" onerror="this.src=\'/Common/Images/default-profile-picture.png\'" />' +
                    '<div style="flex:1; min-width:0;">' +
                    '<div style="font-size:12px; color:#6c757d;">' +
                    '<strong style="color:#341F97;">' + $('<span/>').text(userName).html() + '</strong>' +
                    (dateStr ? ' <span style="margin-left:8px;">' + dateStr + '</span>' : '') +
                    '</div>' +
                    '<div style="font-size:13px; margin-top:2px; white-space:pre-wrap; word-break:break-word;">' + noteText + '</div>' +
                    '</div></div>';
                $timeline.append(html);
            }
            // Scroll to top (latest entry)
            $timeline.scrollTop(0);
        }

        function parseActionsJson(raw) {
            if (!raw) return [];
            try {
                var parsed = JSON.parse(raw);
                if (Array.isArray(parsed)) return parsed;
            } catch (e) { }
            return [];
        }

        // ── Dynamic Task List ──
        var _taskItems = [];

        function restoreTasksFromJson(actions) {
            _taskItems = [];
            for (var i = 0; i < actions.length; i++) {
                var a = actions[i];
                if (a.type === 1) {
                    // Backward compat: old format had cat 1-4 with desc
                    var taskText = a.text || a.desc || '';
                    if (!taskText && a.cat) {
                        var oldLabels = { 1: 'Send Company/Product Info', 2: 'Send Proposal', 3: 'Send Quotation', 4: 'Schedule Demo' };
                        taskText = oldLabels[a.cat] || '';
                    }
                    if (taskText) {
                        _taskItems.push({
                            text: taskText,
                            isCompleted: a.isCompleted || a.done || false,
                            completedAt: a.completedAt || a.doneDate || null,
                            completedBy: a.completedBy || null,
                            createdAt: a.createdAt || null,
                            createdBy: a.createdBy || null
                        });
                    }
                }
            }
            renderTasksList();
            updateTaskBadge();
        }

        function renderTasksList() {
            var $list = $('#tasksList');
            $list.empty();
            if (_taskItems.length === 0) {
                $list.html('<div class="text-muted text-center p-2" style="font-size:12px;">' + app.localize('NoData') + '</div>');
                return;
            }
            for (var i = 0; i < _taskItems.length; i++) {
                var t = _taskItems[i];
                var checkedAttr = t.isCompleted ? ' checked' : '';
                var doneStyle = t.isCompleted ? 'text-decoration:line-through; opacity:0.6;' : '';
                var doneInfo = '';
                if (t.isCompleted && t.completedAt) {
                    doneInfo = '<small class="text-muted ml-2">' + moment(t.completedAt).format('DD MMM YYYY HH:mm') + '</small>';
                }
                var html = '<div class="d-flex align-items-center py-1 px-2 mb-1 task-item" data-index="' + i + '" style="background:#f8f9fa; border-radius:6px; ' + doneStyle + '">' +
                    '<input type="checkbox" class="task-complete-check mr-2" style="cursor:pointer;"' + checkedAttr + ' />' +
                    '<div style="flex:1; min-width:0;">' +
                    '<span style="font-size:13px;">' + $('<span/>').text(t.text).html() + '</span>' +
                    doneInfo +
                    '</div>' +
                    '<button type="button" class="btn btn-sm btn-link text-danger remove-task-btn p-0 ml-2" title="Remove"><i class="fa fa-times"></i></button>' +
                    '</div>';
                $list.append(html);
            }
        }

        function addNewTask() {
            var text = $.trim($('#newTaskInput').val());
            if (!text) return;
            _taskItems.push({
                text: text,
                isCompleted: false,
                completedAt: null,
                completedBy: null,
                createdAt: new Date().toISOString(),
                createdBy: abp.session.userId
            });
            renderTasksList();
            $('#newTaskInput').val('').focus();
            updateTaskBadge();
        }

        function updateTaskBadge() {
            var count = _taskItems.length;
            if (count > 0) {
                var completed = _taskItems.filter(function (t) { return t.isCompleted; }).length;
                $('#tasksBadge').text(completed + '/' + count).show();
            } else {
                $('#tasksBadge').hide();
            }
        }

        function collectTasksJson() {
            var tasks = [];
            for (var i = 0; i < _taskItems.length; i++) {
                var t = _taskItems[i];
                tasks.push({
                    type: 1,
                    text: t.text,
                    isCompleted: t.isCompleted,
                    completedAt: t.completedAt,
                    completedBy: t.completedBy,
                    createdAt: t.createdAt,
                    createdBy: t.createdBy
                });
            }
            return tasks;
        }

        // ── Pipeline Status Auto-Suggest (Outcome-based) ──
        // 1=Lead, 2=Qualified, 3=Opportunity, 4=Customer/Won, 5=Lost, 6=Dormant
        // Allowed options per outcome level (first = system default):
        //   Unknown     → [1]
        //   0%          → [5, 6, 1]
        //   20%         → [1, 6, 5]
        //   40%         → [2, 6, 5]
        //   60%         → [3, 6, 5]
        //   80%         → [3, 6, 5]
        //   100%        → [4]
        var _userOverridePipeline = false;

        var _pipelineRules = {
            '':   { allowed: ['1'], defaultVal: '1' },
            '0':  { allowed: ['5', '6', '1'], defaultVal: '5' },
            '20': { allowed: ['1', '6', '5'], defaultVal: '1' },
            '40': { allowed: ['2', '6', '5'], defaultVal: '2' },
            '60': { allowed: ['3', '6', '5'], defaultVal: '3' },
            '80': { allowed: ['3', '6', '5'], defaultVal: '3' },
            '100':{ allowed: ['4'], defaultVal: '4' }
        };

        function applyPipelineRules() {
            var outcomeVal = $('#SalesVisit_Outcome').val() || '';
            var rule = _pipelineRules[outcomeVal] || _pipelineRules[''];
            var $pipeline = $('#SalesVisit_PipelineStatus');

            // Enable/disable options based on allowed list
            $pipeline.find('option').each(function () {
                var val = $(this).val();
                if (val === '') return; // placeholder always enabled
                if (rule.allowed.indexOf(val) >= 0) {
                    $(this).prop('disabled', false);
                } else {
                    $(this).prop('disabled', true);
                }
            });

            // Auto-select default if user hasn't manually overridden
            if (!_userOverridePipeline) {
                $pipeline.val(rule.defaultVal).trigger('change.select2');
                $('#pipelineStatusHint').show();
            } else {
                // If user's current selection is no longer allowed, reset to default
                var currentVal = $pipeline.val();
                if (currentVal && rule.allowed.indexOf(currentVal) < 0) {
                    $pipeline.val(rule.defaultVal).trigger('change.select2');
                    $('#pipelineStatusHint').show();
                    _userOverridePipeline = false;
                }
            }
        }

        // ── SalesReminder Modal ──
        var _reminderModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/SalesReminders/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SalesReminders/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditSalesReminderModal'
        });
        var _salesRemindersService = abp.services.app.salesReminders;

        function loadVisitReminders() {
            var visitId = parseInt($('#SalesVisit_Id').val());
            if (!visitId) {
                $('#noRemindersMsg').show();
                $('#visitRemindersTable').hide();
                $('#remindersBadge').hide();
                return;
            }
            _salesRemindersService.getAll({
                salesVisitIdFilter: visitId,
                maxResultCount: 50,
                skipCount: 0
            }).done(function (result) {
                var $tbody = $('#remindersTableBody');
                $tbody.empty();
                if (result.items && result.items.length > 0) {
                    $('#visitRemindersTable').show();
                    $('#noRemindersMsg').hide();
                    $('#remindersBadge').text(result.items.length).show();
                    $('#remindersCollapseBody').addClass('show');
                    var priorityMap = { 1: { label: app.localize('Low'), cls: 'badge-secondary' }, 2: { label: app.localize('Medium'), cls: 'badge-info' }, 3: { label: app.localize('High'), cls: 'badge-warning' }, 4: { label: app.localize('Critical'), cls: 'badge-danger' } };
                    var statusMap = { 0: { label: app.localize('Pending'), cls: 'badge-warning' }, 1: { label: app.localize('Completed'), cls: 'badge-success' }, 2: { label: app.localize('Dismissed'), cls: 'badge-secondary' } };
                    $.each(result.items, function (i, item) {
                        var r = item.salesReminder;
                        var p = priorityMap[r.priority] || { label: r.priority, cls: 'badge-secondary' };
                        var s = statusMap[r.status] || { label: r.status, cls: 'badge-secondary' };
                        var dateStr = r.reminderDate ? moment(r.reminderDate).format('YYYY-MM-DD HH:mm') : '';
                        $tbody.append(
                            '<tr>' +
                            '<td>' + dateStr + '</td>' +
                            '<td>' + (r.message || '') + '</td>' +
                            '<td><span class="badge ' + p.cls + '">' + p.label + '</span></td>' +
                            '<td><span class="badge ' + s.cls + '">' + s.label + '</span></td>' +
                            '<td><button type="button" class="btn btn-xs btn-outline-primary edit-reminder-btn" data-id="' + r.id + '" title="' + app.localize('Edit') + '"><i class="fas fa-pencil-alt"></i></button></td>' +
                            '</tr>'
                        );
                    });
                } else {
                    $('#visitRemindersTable').hide();
                    $('#noRemindersMsg').show();
                    $('#remindersBadge').hide();
                }
            });
        }

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').each(function () {
                flatpickr(this, {
                    dateFormat: 'Y-m-d',
                    locale: abp.localization.currentLanguage.name === 'ar' ? 'ar' : 'default'
                });
            });
            $('#areaId').select2({
                placeholder: 'Select Area',
                allowClear: true,
                width: 'resolve',
            });
            modal.find('#salesCompanyId').select2({
                placeholder: "Select Company",
                allowClear: true,
                width: 'resolve'
            });
            modal.find('#SalesVisit_VisitType').select2({
                placeholder: "Select VisitType",
                allowClear: true,
                width: 'resolve'
            });
            modal.find('#saleserviceId').select2({
                placeholder: "Select Services",
                allowClear: true,
                width: 'resolve',
                multiple: true
            });

            // Pre-select services in edit mode
            var selectedIdsJson = modal.find('#SelectedServiceIdsJson').val();
            if (selectedIdsJson) {
                try {
                    var selectedIds = JSON.parse(selectedIdsJson);
                    if (selectedIds && selectedIds.length > 0) {
                        var strIds = selectedIds.map(function(id) { return id.toString(); });
                        modal.find('#saleserviceId').val(strIds).trigger('change');
                    }
                } catch (e) { }
            }

            modal.find('#SalesVisit_Outcome').select2({
                placeholder: "Select Outcome",
                allowClear: true,
                width: 'resolve'
            });

            modal.find('#SalesVisit_Currency').select2({
                placeholder: app.localize('SelectCurrency'),
                allowClear: true,
                width: 'resolve'
            });

            // Pipeline status icons map
            var pipelineIcons = {
                '1': 'fa-user-plus',
                '2': 'fa-clipboard-check',
                '3': 'fa-bullseye',
                '4': 'fa-trophy',
                '5': 'fa-times-circle',
                '6': 'fa-moon'
            };

            function formatPipelineOption(option) {
                if (!option.id) return option.text;
                var icon = pipelineIcons[option.id] || '';
                if (!icon) return option.text;
                return $('<span><i class="fas ' + icon + ' mr-1"></i>' + option.text + '</span>');
            }

            // Pipeline status select2 with icons
            modal.find('#SalesVisit_PipelineStatus').select2({
                placeholder: app.localize('SelectPipelineStatus'),
                allowClear: true,
                width: 'resolve',
                templateResult: formatPipelineOption,
                templateSelection: formatPipelineOption
            });

            // Auto-suggest pipeline on Outcome change (primary trigger)
            modal.find('#SalesVisit_Outcome').on('change', function () {
                _userOverridePipeline = false;
                applyPipelineRules();
            });

            // Track user manual override
            modal.find('#SalesVisit_PipelineStatus').on('select2:select select2:clear', function () {
                _userOverridePipeline = true;
                $('#pipelineStatusHint').hide();
            });

            _userOverridePipeline = false;

            // Apply pipeline rules on initial load (disable non-applicable options)
            var existingPipeline = modal.find('#SalesVisit_PipelineStatus').val();
            applyPipelineRules();
            // In edit mode, restore the saved pipeline value
            if (existingPipeline && existingPipeline !== '') {
                modal.find('#SalesVisit_PipelineStatus').val(existingPipeline).trigger('change.select2');
                _userOverridePipeline = true;
                $('#pipelineStatusHint').hide();
            }

            _$salesVisitInformationForm = _modalManager.getModal().find('form[name=SalesVisitInformationsForm]');
            _$salesVisitInformationForm.validate();

            // ── Could Not Meet toggle ──
            modal.find('#SalesVisit_CouldNotMeet').off('change').on('change', function () {
                if ($(this).is(':checked')) {
                    modal.find('#meetingDetailsSection').slideUp(200);
                } else {
                    modal.find('#meetingDetailsSection').slideDown(200);
                }
            });

            // ── Planned vs Unplanned visit logic ──
            var isUnplanned = modal.find('#IsUnplannedVisit').val() === 'true';
            var companyVal = modal.find('#salesCompanyId').val();

            if (isUnplanned) {
                // Unplanned: show Area & Company dropdowns, hide context bar
                modal.find('#areaDropdownWrapper').show();
                modal.find('#companyDropdownWrapper').show();
                modal.find('#visitContextBar').hide();
            } else {
                // Planned: hide dropdowns, show context bar, lock company
                modal.find('#areaDropdownWrapper').hide();
                modal.find('#companyDropdownWrapper').hide();
                modal.find('#visitContextBar').show();
                if (companyVal && companyVal !== '') {
                    modal.find('#salesCompanyId').prop('disabled', true);
                    modal.find('#addNewCompanyBtn').hide();
                }
            }

            // Initialize tasks from existing JSON
            var existingActions = modal.find('#SalesVisit_ActionsJson').val();
            _actionsLog = parseActionsJson(existingActions);
            if (_actionsLog.length > 0) {
                restoreTasksFromJson(_actionsLog);
                var hasTasks = _actionsLog.some(function (a) { return a.type === 1; });
                if (hasTasks) modal.find('#tasksCollapseBody').addClass('show');
            }

            // Add Task button + Enter key
            modal.find('#addTaskBtn').off('click').on('click', function () {
                addNewTask();
            });
            modal.find('#newTaskInput').off('keypress').on('keypress', function (e) {
                if (e.which === 13) { e.preventDefault(); addNewTask(); }
            });

            // Task checkbox toggle
            modal.find('#tasksList').off('change', '.task-complete-check').on('change', '.task-complete-check', function () {
                var idx = parseInt($(this).closest('.task-item').data('index'));
                if (idx >= 0 && idx < _taskItems.length) {
                    if ($(this).is(':checked')) {
                        _taskItems[idx].isCompleted = true;
                        _taskItems[idx].completedAt = new Date().toISOString();
                        _taskItems[idx].completedBy = abp.session.userId;
                    } else {
                        _taskItems[idx].isCompleted = false;
                        _taskItems[idx].completedAt = null;
                        _taskItems[idx].completedBy = null;
                    }
                    renderTasksList();
                    updateTaskBadge();
                }
            });

            // Remove task
            modal.find('#tasksList').off('click', '.remove-task-btn').on('click', '.remove-task-btn', function () {
                var idx = parseInt($(this).closest('.task-item').data('index'));
                if (idx >= 0 && idx < _taskItems.length) {
                    _taskItems.splice(idx, 1);
                    renderTasksList();
                    updateTaskBadge();
                }
            });

            // ── Reminders ──
            loadVisitReminders();

            modal.find('#setReminderBtn').off('click').on('click', function () {
                var visitId = parseInt($('#SalesVisit_Id').val());
                if (!visitId) {
                    abp.message.info(app.localize('SaveVisitFirstToAddReminders'));
                    return;
                }
                var companyId = parseInt($('#salesCompanyId').val()) || null;
                _reminderModal.open({ salesVisitId: visitId, salesCompanyId: companyId });
            });

            modal.find('#remindersTableBody').off('click', '.edit-reminder-btn').on('click', '.edit-reminder-btn', function () {
                var reminderId = $(this).data('id');
                _reminderModal.open({ id: reminderId });
            });

            abp.event.on('app.createOrEditSalesReminderModalSaved', function () {
                loadVisitReminders();
            });

        };

		          $('#OpenUserLookupTableButton').click(function () {

            var salesVisit = _$salesVisitInformationForm.serializeFormToObject();

            _SalesVisituserLookupTableModal.open({ id: salesVisit.userId, displayName: salesVisit.userName }, function (data) {
                _$salesVisitInformationForm.find('input[name=userName]').val(data.displayName);
                _$salesVisitInformationForm.find('input[name=userId]').val(data.id);
            });
        });

		$('#ClearUserNameButton').click(function () {
                _$salesVisitInformationForm.find('input[name=userName]').val('');
                _$salesVisitInformationForm.find('input[name=userId]').val('');
        });

        $('#OpenSalesCompanyLookupTableButton').click(function () {

            var salesVisit = _$salesVisitInformationForm.serializeFormToObject();

            _SalesVisitsalesCompanyLookupTableModal.open({ id: salesVisit.salesCompanyId, displayName: salesVisit.salesCompanyName }, function (data) {
                _$salesVisitInformationForm.find('input[name=salesCompanyName]').val(data.displayName);
                _$salesVisitInformationForm.find('input[name=salesCompanyId]').val(data.id);
            });
        });

		$('#ClearSalesCompanyNameButton').click(function () {
                _$salesVisitInformationForm.find('input[name=salesCompanyName]').val('');
                _$salesVisitInformationForm.find('input[name=salesCompanyId]').val('');
        });

        // Add New Company button → open SalesCompanies modal
        $('#addNewCompanyBtn').click(function () {
            _createSalesCompanyModal.open();
        });

        // After new company is saved, reload the company dropdown and select the new one
        abp.event.on('app.createOrEditSalesCompanyModalSaved', function () {
            var _salesVisitsService2 = abp.services.app.salesVisits;
            _salesVisitsService2.getAllSalesCompanyForTableDropdown().done(function (companies) {
                var $dd = $('#salesCompanyId');
                var currentVal = $dd.val();
                $dd.empty();
                $dd.append('<option value="">' + app.localize('SelectASalesCompany') + '</option>');
                $.each(companies, function (i, c) {
                    $dd.append('<option value="' + c.id + '">' + c.displayName + '</option>');
                });
                // Select the last added company (highest ID)
                if (companies && companies.length > 0) {
                    var lastCompany = companies[companies.length - 1];
                    $dd.val(lastCompany.id);
                }
                $dd.trigger('change');
            });
        });

        this.save = function () {

            if (!_$salesVisitInformationForm.valid()) {
                return;
            }
            if ($('#SalesVisit_UserId').prop('required') && $('#SalesVisit_UserId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }
            if ($('#SalesVisit_SalesCompanyId').prop('required') && $('#SalesVisit_SalesCompanyId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('SalesCompany')));
                return;
            }

            // Re-enable disabled dropdowns so they get serialized (hidden but still in form)
            var $companyDd = $('#salesCompanyId');
            var wasDisabled = $companyDd.prop('disabled');
            if (wasDisabled) $companyDd.prop('disabled', false);

            var salesVisit = _$salesVisitInformationForm.serializeFormToObject();

            // Re-disable after serialization
            if (wasDisabled) $companyDd.prop('disabled', true);

            // Ensure company & area IDs are explicitly set (dropdowns are hidden in UI)
            if (!salesVisit.salesCompanyId) salesVisit.salesCompanyId = parseInt($('#salesCompanyId').val()) || null;
            if (!salesVisit.areaId) salesVisit.areaId = parseInt($('#areaId').val()) || null;
            salesVisit.parentId = parseInt($('#ParentId').val()) || null;

            // Combine date + time into VisitDate
            var dateVal = $('#SalesVisit_VisitDate').val();
            var timeVal = $('#SalesVisit_VisitTime').val();
            if (dateVal && timeVal) {
                salesVisit.visitDate = dateVal + 'T' + timeVal + ':00';
            } else if (dateVal) {
                salesVisit.visitDate = dateVal + 'T00:00:00';
            }

            // Collect multi-select service IDs
            var selectedServiceIds = $('#saleserviceId').val();
            salesVisit.serviceIds = selectedServiceIds ? selectedServiceIds.map(function(id) { return parseInt(id); }) : [];

            // Collect tasks into JSON
            var tasks = collectTasksJson();
            $('#SalesVisit_ActionsJson').val(tasks.length > 0 ? JSON.stringify(tasks) : '');
            salesVisit.actionsJson = $('#SalesVisit_ActionsJson').val();

            // Pipeline status
            salesVisit.companyPipelineStatus = parseInt($('#SalesVisit_PipelineStatus').val()) || null;

            // Could not meet
            salesVisit.couldNotMeet = $('#SalesVisit_CouldNotMeet').is(':checked');

            // Estimated value & currency
            var estVal = $('#SalesVisit_EstimatedValue').val();
            salesVisit.estimatedValue = estVal ? parseFloat(estVal) : null;
            salesVisit.currency = parseInt($('#SalesVisit_Currency').val()) || null;

			 _modalManager.setBusy(true);
			 _salesVisitsService.createOrEdit(
				salesVisit
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditSalesVisitModalSaved', {
                   salesCompanyId: parseInt($('#salesCompanyId').val()) || 0,
                   salesCompanyName: $('#salesCompanyId option:selected').text() || '',
                   visitDate: $('#SalesVisit_VisitDate').val() || ''
               });
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };


    };
})(jQuery);
