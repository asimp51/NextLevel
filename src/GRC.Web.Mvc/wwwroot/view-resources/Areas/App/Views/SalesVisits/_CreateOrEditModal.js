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

        // ── Pipeline Status Auto-Calc from Interest Level ──
        // Interest → Pipeline: 0/100→1(Prospect), 5→2(Qualified Lead),
        // 25/50→3(Active Opportunity), 75→4(Negotiation), 95→5(Verbal Commitment)
        var _pipelineMap = {
            0: { status: 1, label: app.localize('Prospect'), color: '#6c757d' },
            5: { status: 2, label: app.localize('QualifiedLead'), color: '#6c757d' },
            25: { status: 3, label: app.localize('ActiveOpportunity'), color: '#42A5F5' },
            50: { status: 3, label: app.localize('ActiveOpportunity'), color: '#42A5F5' },
            75: { status: 4, label: app.localize('Negotiation'), color: '#1976D2' },
            95: { status: 5, label: app.localize('VerbalCommitment'), color: '#0D47A1' },
            100: { status: 1, label: app.localize('Prospect'), color: '#6c757d' }
        };

        var _pipelineLabels = {
            1: { label: app.localize('Prospect'), color: '#6c757d' },
            2: { label: app.localize('QualifiedLead'), color: '#6c757d' },
            3: { label: app.localize('ActiveOpportunity'), color: '#42A5F5' },
            4: { label: app.localize('Negotiation'), color: '#1976D2' },
            5: { label: app.localize('VerbalCommitment'), color: '#0D47A1' }
        };

        function getMaxPipelineFromTable() {
            var maxPipeline = 1;
            $('#servicesTableBody .service-row').each(function () {
                var il = parseInt($(this).find('.svc-interest-dd').val()) || 0;
                var mapped = _pipelineMap[il];
                if (mapped && mapped.status > maxPipeline) {
                    maxPipeline = mapped.status;
                }
            });
            return maxPipeline;
        }

        function updatePipelineTag() {
            var ps = getMaxPipelineFromTable();
            var info = _pipelineLabels[ps] || _pipelineLabels[1];
            var $tag = $('#autoPipelineTag');
            if ($tag.length) {
                $tag.text(info.label).css('background', info.color);
            }
        }

        function addServiceRow(data) {
            var template = $('#serviceRowTemplate').html();
            var $row = $(template);
            if (data) {
                if (data.estimatedValue != null) $row.find('.svc-estimated').val(data.estimatedValue);
                if (data.currency) $row.find('.svc-currency-dd').val(data.currency);
            }
            $('#servicesTableBody').append($row);

            // Init Select2 on dropdowns first, then set values
            $row.find('.svc-interest-dd').select2({
                minimumResultsForSearch: -1,
                width: '100%',
                templateResult: formatInterestLevelOption,
                templateSelection: formatInterestLevelSelection
            }).on('change', function () {
                updatePipelineTag();
            });

            $row.find('.svc-service-dd').select2({ width: '100%', placeholder: app.localize('SelectService'), allowClear: true });

            // Set values after Select2 init so they display correctly
            if (data) {
                if (data.serviceId) $row.find('.svc-service-dd').val(data.serviceId).trigger('change.select2');
                if (data.interestLevel != null) $row.find('.svc-interest-dd').val(String(data.interestLevel)).trigger('change.select2');
            }

            updatePipelineTag();
        }

        function collectServicesJson() {
            var services = [];
            $('#servicesTableBody .service-row').each(function () {
                var serviceId = parseInt($(this).find('.svc-service-dd').val()) || null;
                var interestLevel = parseInt($(this).find('.svc-interest-dd').val());
                var estimatedValue = parseFloat($(this).find('.svc-estimated').val()) || null;
                var currency = parseInt($(this).find('.svc-currency-dd').val()) || null;
                if (serviceId) {
                    services.push({
                        serviceId: serviceId,
                        interestLevel: isNaN(interestLevel) ? null : interestLevel,
                        estimatedValue: estimatedValue,
                        currency: currency
                    });
                }
            });
            return services;
        }

        function escapeHtml(text) {
            if (!text) return '';
            return $('<span/>').text(text).html();
        }

        // ── Load Company Contact Details into table panel ──
        function loadCompanyContactDetails(companyId, modal) {
            if (!companyId) {
                modal.find('#visitContextWebsite').html('<i class="fas fa-globe mr-1 text-info"></i><span class="text-muted">—</span>');
                modal.find('#companyContactsTableBody').empty();
                modal.find('#contactsCountBadge').hide();
                modal.find('#previousVisitsPanel').hide();
                return;
            }
            _salesVisitsService.getCompanyContactDetails(parseInt(companyId)).done(function (result) {
                if (!result) {
                    modal.find('#visitContextWebsite').html('<i class="fas fa-globe mr-1 text-info"></i><span class="text-muted">—</span>');
                    modal.find('#companyContactsTableBody').empty();
                    modal.find('#contactsCountBadge').hide();
                    return;
                }
                // Show website in context bar
                if (result.webAddress) {
                    modal.find('#visitContextWebsite').html('<i class="fas fa-globe mr-1 text-info"></i><a href="' + (result.webAddress.indexOf('http') === 0 ? '' : 'https://') + escapeHtml(result.webAddress) + '" target="_blank" style="color:#17a2b8;">' + escapeHtml(result.webAddress) + '</a>');
                } else {
                    modal.find('#visitContextWebsite').html('<i class="fas fa-globe mr-1 text-info"></i><span class="text-muted">—</span>');
                }
                // Show company contacts as read-only rows in the same table
                var $tbody = modal.find('#companyContactsTableBody');
                $tbody.empty();
                var contactCount = 0;
                // Primary contact from company fields
                if (result.contactPerson || result.phone || result.email) {
                    contactCount++;
                    $tbody.append(
                        '<tr class="company-contact-row" style="background:#f0f4ff;">' +
                        '<td>' + escapeHtml(result.contactPerson || '') + '</td>' +
                        '<td>—</td>' +
                        '<td>' + escapeHtml(result.phone || '') + '</td>' +
                        '<td>' + escapeHtml(result.email || '') + '</td>' +
                        '<td></td>' +
                        '</tr>'
                    );
                }
                // Additional contacts from ContactsJson
                if (result.contactsJson) {
                    try {
                        var contacts = JSON.parse(result.contactsJson);
                        if (Array.isArray(contacts) && contacts.length > 0) {
                            contacts.forEach(function (c) {
                                if (c.name || c.phone || c.email) {
                                    contactCount++;
                                    $tbody.append(
                                        '<tr class="company-contact-row" style="background:#f8f9fa;">' +
                                        '<td>' + escapeHtml(c.name || '') + '</td>' +
                                        '<td>' + escapeHtml(c.designation || '') + '</td>' +
                                        '<td>' + escapeHtml(c.phone || '') + '</td>' +
                                        '<td>' + escapeHtml(c.email || '') + '</td>' +
                                        '<td></td>' +
                                        '</tr>'
                                    );
                                }
                            });
                        }
                    } catch (e) { }
                }
                if (contactCount > 0) {
                    modal.find('#contactsCountBadge').text(contactCount).show();
                } else {
                    modal.find('#contactsCountBadge').hide();
                }

                // Pre-populate pipeline tag from company's current status
                if (result.pipelineStatus) {
                    var info = _pipelineLabels[result.pipelineStatus] || _pipelineLabels[1];
                    modal.find('#autoPipelineTag').text(info.label).css('background', info.color);
                }

                // Pre-populate services from latest visit (only for new visits, not edit mode)
                var isEditMode = parseInt(modal.find('#SalesVisit_Id').val()) > 0;
                if (!isEditMode && result.latestServicesJson) {
                    try {
                        var latestServices = JSON.parse(result.latestServicesJson);
                        if (latestServices && latestServices.length > 0 && $('#servicesTableBody .service-row').length <= 1) {
                            // Clear the default empty row
                            $('#servicesTableBody').empty();
                            latestServices.forEach(function (svc) {
                                addServiceRow(svc);
                            });
                            updatePipelineTag();
                        }
                    } catch (e) { }
                }
            });

            // Also load previous visits for this company
            loadPreviousVisits(companyId, modal);
        }

        // ── Load Previous Visits for Company ──
        function loadPreviousVisits(companyId, modal) {
            if (!companyId) {
                modal.find('#previousVisitsPanel').hide();
                return;
            }
            modal.find('#previousVisitsPanel').show();
            modal.find('#previousVisitsLoading').show();
            modal.find('#previousVisitsTable').hide();
            modal.find('#noPreviousVisitsMsg').hide();

            var currentVisitId = parseInt(modal.find('#SalesVisit_Id').val()) || 0;

            _salesVisitsService.getVisitsByCompany(parseInt(companyId)).done(function (visits) {
                modal.find('#previousVisitsLoading').hide();
                var $tbody = modal.find('#previousVisitsTableBody');
                $tbody.empty();

                // Exclude current visit from list
                var filtered = visits.filter(function (v) { return v.salesVisit.id !== currentVisitId; });

                if (filtered.length > 0) {
                    var visitTypeMap = {
                        1: app.localize('NewVisit'),
                        2: app.localize('FollowUp'),
                        3: app.localize('Presentation'),
                        4: app.localize('Closing')
                    };
                    var outcomeMap = {
                        1: app.localize('Won'),
                        2: app.localize('Interested'),
                        3: app.localize('Neutral'),
                        4: app.localize('NotInterested'),
                        5: app.localize('CouldNotMeet')
                    };

                    filtered.forEach(function (v) {
                        var noteText = v.salesVisit.notes || '';
                        $tbody.append(
                            '<tr>' +
                            '<td>' + (v.salesVisit.visitDate ? moment(v.salesVisit.visitDate).format('L LT') : '') + '</td>' +
                            '<td>' + escapeHtml(v.userName || '') + '</td>' +
                            '<td>' + (visitTypeMap[v.salesVisit.visitType] || '') + '</td>' +
                            '<td>' + (outcomeMap[v.salesVisit.outcome] || '') + '</td>' +
                            '<td>' + escapeHtml(noteText.length > 60 ? noteText.substring(0, 60) + '...' : noteText) + '</td>' +
                            '</tr>'
                        );
                    });
                    modal.find('#previousVisitsTable').show();
                    modal.find('#previousVisitsCountBadge').text(filtered.length).show();
                } else {
                    modal.find('#noPreviousVisitsMsg').show();
                    modal.find('#previousVisitsCountBadge').hide();
                }
            }).fail(function () {
                modal.find('#previousVisitsLoading').hide();
                modal.find('#noPreviousVisitsMsg').show();
            });
        }

        // ── Contact Rows ──
        function addContactRow(data) {
            var template = $('#contactRowTemplate').html();
            var $row = $(template);
            if (data) {
                if (data.name) $row.find('.contact-name').val(data.name);
                if (data.designation) $row.find('.contact-designation').val(data.designation);
                if (data.phone) $row.find('.contact-phone').val(data.phone);
                if (data.email) $row.find('.contact-email').val(data.email);
            }
            $('#contactsTableBody').append($row);
        }

        function collectContactsJson() {
            var companyUrl = $.trim($('#CompanyUrlInput').val());
            var contacts = [];
            $('#contactsTableBody .contact-row').each(function () {
                var name = $.trim($(this).find('.contact-name').val());
                var designation = $.trim($(this).find('.contact-designation').val());
                var phone = $.trim($(this).find('.contact-phone').val());
                var email = $.trim($(this).find('.contact-email').val());
                if (name || designation || phone || email) {
                    contacts.push({
                        name: name,
                        designation: designation,
                        phone: phone,
                        email: email
                    });
                }
            });
            return JSON.stringify({ companyUrl: companyUrl, contacts: contacts });
        }

        function formatInterestLevelOption(option) {
            if (!option.id) return option.text;
            var $el = $(option.element);
            var bgColor = $el.data('color') || '#F5F5F5';
            return $('<span style="display:inline-flex;align-items:center;"><span style="display:inline-block;width:10px;height:10px;border-radius:50%;background:' + bgColor + ';border:1px solid #ccc;margin-right:6px;"></span>' + option.text + '</span>');
        }

        function formatInterestLevelSelection(option) {
            if (!option.id) return option.text;
            var $el = $(option.element);
            var bgColor = $el.data('color') || '#F5F5F5';
            var textColor = $el.data('text-color') || '#333';
            return $('<span style="display:inline-flex;align-items:center;font-size:11px;"><span style="display:inline-block;width:8px;height:8px;border-radius:50%;background:' + bgColor + ';border:1px solid #ccc;margin-right:5px;flex-shrink:0;"></span>' + option.text + '</span>');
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

            // Init flatpickr time picker for visit time
            flatpickr(modal.find('#SalesVisit_VisitTime')[0], {
                enableTime: true,
                noCalendar: true,
                dateFormat: 'H:i',
                time_24hr: true,
                locale: abp.localization.currentLanguage.name === 'ar' ? 'ar' : 'default'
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
            // ── Services Table Init ──
            // Load existing services from JSON (edit mode)
            var existingServicesJson = modal.find('#ServicesJsonInput').val();
            if (existingServicesJson) {
                try {
                    var existingServices = JSON.parse(existingServicesJson);
                    if (existingServices && existingServices.length > 0) {
                        existingServices.forEach(function (svc) {
                            addServiceRow(svc);
                        });
                    }
                } catch (e) { }
            }
            // If no existing services, add one empty row
            if ($('#servicesTableBody .service-row').length === 0) {
                addServiceRow();
            }

            // Add service row button
            modal.find('#btnAddServiceRow').off('click').on('click', function () {
                addServiceRow();
            });

            // Remove service row
            $(document).off('click', '.btn-remove-svc-row').on('click', '.btn-remove-svc-row', function () {
                $(this).closest('.service-row').remove();
                updatePipelineTag();
                // Always keep at least one row
                if ($('#servicesTableBody .service-row').length === 0) {
                    addServiceRow();
                }
            });

            // Init info icon popover with JS-built content (avoids HTML attribute quote issues)
            var popoverContent =
                '<ul style="list-style:none;padding:0;margin:0;font-size:11px;line-height:1.8;">' +
                '<li><span style="display:inline-block;width:10px;height:10px;border-radius:50%;background:#F5F5F5;border:1px solid #ccc;margin-right:6px;"></span><b>' + app.localize('Lost') + '/ ' + app.localize('NoInterest') + ' (0%)</b> — Pursuit ended</li>' +
                '<li><span style="display:inline-block;width:10px;height:10px;border-radius:50%;background:#E3F2FD;border:1px solid #ccc;margin-right:6px;"></span><b>' + app.localize('LeadQualification') + ' (5%)</b> — Initial contact</li>' +
                '<li><span style="display:inline-block;width:10px;height:10px;border-radius:50%;background:#90CAF9;margin-right:6px;"></span><b>' + app.localize('LowInterest') + ' (25%)</b> — Acknowledges need</li>' +
                '<li><span style="display:inline-block;width:10px;height:10px;border-radius:50%;background:#42A5F5;margin-right:6px;"></span><b>' + app.localize('ModerateInterest') + ' (50%)</b> — Pain point identified</li>' +
                '<li><span style="display:inline-block;width:10px;height:10px;border-radius:50%;background:#1976D2;margin-right:6px;"></span><b>' + app.localize('HighInterest') + ' (75%)</b> — Proposal delivered</li>' +
                '<li><span style="display:inline-block;width:10px;height:10px;border-radius:50%;background:#0D47A1;margin-right:6px;"></span><b>' + app.localize('Committed') + ' (95%)</b> — Verbal agreement</li>' +
                '<li><span style="display:inline-block;width:10px;height:10px;border-radius:50%;background:#F5F5F5;border:1px solid #ccc;margin-right:6px;"></span><b>' + app.localize('Won') + ' (100%)</b> — Contract signed</li>' +
                '</ul>';
            modal.find('#interestLevelInfoIcon').popover({
                container: 'body',
                trigger: 'hover',
                html: true,
                placement: 'right',
                title: app.localize('InterestLevel'),
                content: popoverContent
            });

            // Update pipeline tag on initial load
            updatePipelineTag();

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
                // Unplanned: show Area & Company dropdowns
                modal.find('#areaDropdownWrapper').show();
                modal.find('#companyDropdownWrapper').show();
                // Show context bar but with placeholder text until selections are made
                modal.find('#visitContextBar').show();
                modal.find('#visitContextCompany').html('<i class="fas fa-building mr-1" style="color:#341F97;"></i><span class="text-muted">—</span>');
                modal.find('#visitContextArea').html('<i class="fas fa-map-marked-alt mr-1 text-success"></i><span class="text-muted">—</span>');

                // Clear company options until area is selected
                if (!modal.find('#areaId').val()) {
                    modal.find('#salesCompanyId').find('option:not(:first)').remove();
                    modal.find('#salesCompanyId').trigger('change.select2');
                }

                // Area change → filter companies by selected area + update context bar
                modal.find('#areaId').off('change.area').on('change.area', function () {
                    var areaId = $(this).val();
                    var selectedText = $(this).find('option:selected').text() || '—';
                    if (!areaId) selectedText = '—';
                    modal.find('#visitContextArea').html('<i class="fas fa-map-marked-alt mr-1 text-success"></i>' + $('<span/>').text(selectedText).html());

                    // Reset company dropdown
                    var $companyDd = modal.find('#salesCompanyId');
                    $companyDd.val(null).trigger('change.context');

                    if (!areaId) {
                        // No area selected → clear company options
                        $companyDd.find('option:not(:first)').remove();
                        $companyDd.trigger('change.select2');
                        return;
                    }

                    // Load companies for the selected area
                    _salesVisitsService.getCompaniesByArea(parseInt(areaId)).done(function (companies) {
                        $companyDd.find('option:not(:first)').remove();
                        $.each(companies, function (i, c) {
                            $companyDd.append('<option value="' + c.id + '">' + c.displayName + '</option>');
                        });
                        $companyDd.trigger('change.select2');
                    });
                });

                // Update context bar and load company details when company changes
                modal.find('#salesCompanyId').off('change.context').on('change.context', function () {
                    var selectedText = $(this).find('option:selected').text() || '—';
                    var companyId = $(this).val();
                    if (!companyId) selectedText = '—';
                    modal.find('#visitContextCompany').html('<i class="fas fa-building mr-1" style="color:#341F97;"></i>' + $('<span/>').text(selectedText).html());
                    loadCompanyContactDetails(companyId, modal);
                });

                // Trigger once if values already set
                if (modal.find('#areaId').val()) modal.find('#areaId').trigger('change.area');
                if (modal.find('#salesCompanyId').val()) modal.find('#salesCompanyId').trigger('change.context');
            } else {
                // Planned: hide dropdowns, show context bar, lock company
                modal.find('#areaDropdownWrapper').hide();
                modal.find('#companyDropdownWrapper').hide();
                modal.find('#visitContextBar').show();
                if (companyVal && companyVal !== '') {
                    modal.find('#salesCompanyId').prop('disabled', true);
                    modal.find('#addNewCompanyBtn').hide();
                    // Load company details (website + contacts) for pre-selected company
                    loadCompanyContactDetails(companyVal, modal);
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

            // ── Contacts Init ──
            var existingContactsJson = modal.find('#ContactsJsonInput').val();
            if (existingContactsJson) {
                try {
                    var parsed = JSON.parse(existingContactsJson);
                    if (parsed.companyUrl) {
                        modal.find('#CompanyUrlInput').val(parsed.companyUrl);
                    }
                    if (parsed.contacts && parsed.contacts.length > 0) {
                        parsed.contacts.forEach(function (c) {
                            addContactRow(c);
                        });
                    }
                } catch (e) { }
            }
            // If no existing contacts, add one empty row
            if ($('#contactsTableBody .contact-row').length === 0) {
                addContactRow();
            }

            // Add contact row button
            modal.find('#btnAddContactRow').off('click').on('click', function () {
                addContactRow();
            });

            // Remove contact row
            $(document).off('click', '.btn-remove-contact-row').on('click', '.btn-remove-contact-row', function () {
                $(this).closest('.contact-row').remove();
                if ($('#contactsTableBody .contact-row').length === 0) {
                    addContactRow();
                }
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

        // After new company is saved, reload the company dropdown filtered by area and select the new one
        abp.event.on('app.createOrEditSalesCompanyModalSaved', function () {
            var areaId = $('#areaId').val();
            var loadPromise;
            if (areaId) {
                loadPromise = _salesVisitsService.getCompaniesByArea(parseInt(areaId));
            } else {
                loadPromise = _salesVisitsService.getAllSalesCompanyForTableDropdown();
            }
            loadPromise.done(function (companies) {
                var $dd = $('#salesCompanyId');
                $dd.find('option:not(:first)').remove();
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

            // Collect services table into JSON
            var servicesArr = collectServicesJson();
            salesVisit.servicesJson = servicesArr.length > 0 ? JSON.stringify(servicesArr) : '';

            // Extract serviceIds for backward compatibility (junction table)
            salesVisit.serviceIds = servicesArr.map(function (s) { return s.serviceId; }).filter(function (id) { return id != null; });

            // Collect tasks into JSON
            var tasks = collectTasksJson();
            $('#SalesVisit_ActionsJson').val(tasks.length > 0 ? JSON.stringify(tasks) : '');
            salesVisit.actionsJson = $('#SalesVisit_ActionsJson').val();

            // Pipeline status auto-calculated from services (no manual dropdown)
            var autoPipeline = getMaxPipelineFromTable();
            salesVisit.companyPipelineStatus = autoPipeline;
            salesVisit.pipelineStatus = autoPipeline;

            // Could not meet
            salesVisit.couldNotMeet = $('#SalesVisit_CouldNotMeet').is(':checked');

            // Collect contacts into JSON
            salesVisit.contactsJson = collectContactsJson();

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
