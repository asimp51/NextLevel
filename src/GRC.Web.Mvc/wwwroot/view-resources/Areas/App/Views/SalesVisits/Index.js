(function () {
    $(function () {

        var _salesVisitsService = abp.services.app.salesVisits;
        var _salesCompaniesService = abp.services.app.salesCompanies;
        var _salesUsersService = abp.services.app.salesUsers;
        var _$salesVisitsTable = $("#SalesVisitsTable");
        var _$salesVisitsTableFilter = $('#SalesVisitsTableFilter');
        var _$salesUserFilter = $('#SalesUserFilter');
        var _$companyFilter = $('#CompanyFilter');
        var _$outcomeFilter = $('#OutcomeFilter');
        var _$visitTypeFilter = $('#VisitTypeFilter');
        var _$minVisitDateFilter = $('#MinVisitDateFilterId');
        var _$maxVisitDateFilter = $('#MaxVisitDateFilterId');

        var _permissions = {
            create: abp.auth.hasPermission('Pages.SalesVisitManager.SalesVisits.Create'),
            edit: abp.auth.hasPermission('Pages.SalesVisitManager.SalesVisits.Edit'),
            'delete': abp.auth.hasPermission('Pages.SalesVisitManager.SalesVisits.Delete')
        };

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + "App/SalesVisits/CreateOrEditModal",
            scriptUrl: abp.appPath + "view-resources/Areas/App/Views/SalesVisits/_CreateOrEditModal.js",
            modalClass: "CreateOrEditSalesVisitModal"
        });

        function renderPipelineBadge(status) {
            var map = {
                1: { label: app.localize('Prospect'), color: '#6c757d' },
                2: { label: app.localize('QualifiedLead'), color: '#6c757d' },
                3: { label: app.localize('ActiveOpportunity'), color: '#42A5F5' },
                4: { label: app.localize('Negotiation'), color: '#1976D2' },
                5: { label: app.localize('VerbalCommitment'), color: '#0D47A1' }
            };
            if (!status || !map[status]) return '<span class="badge1" style="display:inline-block;padding:0.35em 0.65em;font-size:75%;font-weight:700;line-height:1;color:#fff;background:#6c757d;border-radius:1rem;">' + app.localize('Prospect') + '</span>';
            var s = map[status];
            return '<span class="badge1" style="display:inline-block;padding:0.35em 0.65em;font-size:75%;font-weight:700;line-height:1;color:#fff;background:' + s.color + ';border-radius:1rem;">' + s.label + '</span>';
        }

        // Initialize date pickers
        flatpickr(_$minVisitDateFilter[0], {
            dateFormat: 'Y-m-d',
            locale: abp.localization.currentLanguage.name === 'ar' ? 'ar' : 'default'
        });

        flatpickr(_$maxVisitDateFilter[0], {
            dateFormat: 'Y-m-d',
            locale: abp.localization.currentLanguage.name === 'ar' ? 'ar' : 'default'
        });

        // Load filter data
        function loadFilterData() {
        }

        var getFilter = function () {
            return {
                filter: _$salesVisitsTableFilter.val(),
                salesUserId: _$salesUserFilter.val() ? parseInt(_$salesUserFilter.val()) : null,
                salesCompanyId: _$companyFilter.val() ? parseInt(_$companyFilter.val()) : null,
                outcome: _$outcomeFilter.val() ? parseInt(_$outcomeFilter.val()) : null,
                visitType: _$visitTypeFilter.val(),
                minVisitDate: _$minVisitDateFilter.val() ? new Date(_$minVisitDateFilter.val()) : null,
                maxVisitDate: _$maxVisitDateFilter.val() ? new Date(_$maxVisitDateFilter.val()) : null
            };
        };

        var dataTable = _$salesVisitsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: false,
            bFilter: false,
            responsive: true,
            listAction: {
                ajaxFunction: _salesVisitsService.getAll,
                inputFilter: function () {
                    return getFilter();
                }
            },
            columnDefs: [
                {
                    targets: 0,
                    className: 'details-control',
                    orderable: false,
                    data: null,
                    defaultContent: '',
                    render: function (data) {
                        if (data && data.childCount > 0) {
                            return '<span class="child-count-badge" style="cursor:pointer;"><i class="fa fa-chevron-right mr-1" style="font-size:10px;"></i>' + data.childCount + '</span>';
                        }
                        return '<i class="fa fa-chevron-right text-muted" style="font-size:10px;cursor:pointer;opacity:0.4;"></i>';
                    }
                },
                {
                    targets: 1,
                    data: "salesCompanyName",
                    name: "salesCompanyName"
                },
                {
                    targets: 2,
                    data: "interestLevel",
                    orderable: false,
                    render: function (level) {
                        if (level == null) return '';
                        var map = {
                            0:   { label: app.localize('Lost') + ' (0%)', color: '#F5F5F5', textColor: '#333' },
                            5:   { label: app.localize('LeadQualification') + ' (5%)', color: '#E3F2FD', textColor: '#333' },
                            25:  { label: app.localize('LowInterest') + ' (25%)', color: '#90CAF9', textColor: '#fff' },
                            50:  { label: app.localize('ModerateInterest') + ' (50%)', color: '#42A5F5', textColor: '#fff' },
                            75:  { label: app.localize('HighInterest') + ' (75%)', color: '#1976D2', textColor: '#fff' },
                            95:  { label: app.localize('Committed') + ' (95%)', color: '#0D47A1', textColor: '#fff' },
                            100: { label: app.localize('Won') + ' (100%)', color: '#F5F5F5', textColor: '#333' }
                        };
                        var info = map[level];
                        if (!info) return level + '%';
                        return '<span class="badge1" style="display:inline-block;padding:0.35em 0.65em;font-size:75%;font-weight:700;line-height:1;color:' + info.textColor + ';background:' + info.color + ';border-radius:0.25rem;">' + info.label + '</span>';
                    }
                },
                {
                    targets: 3,
                    data: "companyPipelineStatus",
                    orderable: false,
                    render: function (status) {
                        return renderPipelineBadge(status);
                    }
                },
                {
                    targets: 4,
                    data: "lastVisitDate",
                    orderable: false,
                    render: function (date) {
                        if (date) {
                            return moment(date).format('L');
                        }
                        return '<span class="text-muted" style="font-size:11px;">' + app.localize('NeverVisited') + '</span>';
                    }
                },
                {
                    targets: 5,
                    data: "salesVisit.visitDate",
                    name: "visitDate",
                    render: function (visitDate) {
                        if (visitDate) {
                            return moment(visitDate).format('L LT');
                        }
                        return "";
                    }
                },
                {
                    targets: 6,
                    data: "salesVisit.visitType",
                    name: "visitType",
                    render: function (visitType) {
                        if (visitType) {
                            var visitTypeMap = {
                                1: app.localize('NewVisit'),
                                2: app.localize('FollowUp'),
                                3: app.localize('Presentation'),
                                4: app.localize('Closing')
                            };
                            var label = visitTypeMap[visitType] || visitType;
                            return '<span class="badge1 badge-info" ' +
                                'style="display:inline-block;padding:0.35em 0.65em;font-size:75%;font-weight:700;line-height:1;color:#fff;text-align:center;white-space:nowrap;vertical-align:baseline;border-radius:0.25rem;">'
                                + label + '</span>';
                        }
                        return '';
                    }
                },
                {
                    targets: 7,
                    data: null,
                    name: "userName",
                    orderable: false,
                    render: function (data) {
                        var userId = data.salesVisit.userId;
                        var userName = data.userName || '';
                        var avatarUrl = userId
                            ? '/Profile/GetProfilePictureByUser?userId=' + userId
                            : '/Common/Images/default-profile-picture.png';
                        return '<div style="display:flex;align-items:center;gap:6px;">' +
                            '<img src="' + avatarUrl + '" style="width:28px;height:28px;border-radius:50%;object-fit:cover;border:1px solid #ddd;" onerror="this.src=\'/Common/Images/default-profile-picture.png\'" />' +
                            '<span style="font-size:12px;">' + escapeHtml(userName) + '</span>' +
                            '</div>';
                    }
                },
                {
                    targets: 8,
                    data: "reminderCount",
                    orderable: false,
                    render: function (count) {
                        if (!count || count === 0) return '';
                        return '<span class="badge1" style="display:inline-block;padding:0.35em 0.65em;font-size:75%;font-weight:700;line-height:1;color:#fff;background:#ffc107;border-radius:0.25rem;"><i class="fa fa-bell mr-1"></i>' + count + '</span>';
                    }
                },
                {
                    targets: 9,
                    data: "openTaskCount",
                    orderable: false,
                    render: function (count) {
                        if (!count || count === 0) return '';
                        return '<span class="badge1" style="display:inline-block;padding:0.35em 0.65em;font-size:75%;font-weight:700;line-height:1;color:#fff;background:#17a2b8;border-radius:0.25rem;"><i class="fa fa-tasks mr-1"></i>' + count + '</span>';
                    }
                },
                {
                    targets: 10,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                        cssClass: '',
                        text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                        items: [
                            {
                                text: app.localize('View'),
                                iconStyle: 'fas fa-eye mr-2',
                                action: function (data) {
                                    _createOrEditModal.open({ id: data.record.salesVisit.id });
                                }
                            },
                            {
                                text: app.localize('Edit'),
                                iconStyle: 'far fa-edit mr-2',
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal.open({ id: data.record.salesVisit.id });
                                }
                            },
                            {
                                text: app.localize('LogNewVisit'),
                                iconStyle: 'fas fa-plus-circle mr-2',
                                visible: function () {
                                    return _permissions.create;
                                },
                                action: function (data) {
                                    _createOrEditModal.open({
                                        salesCompanyId: data.record.salesVisit.salesCompanyId,
                                        parentId: data.record.salesVisit.id
                                    });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                iconStyle: 'fas fa-trash-alt pr-2',
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteSalesVisit(data.record);
                                }
                            },
                            {}
                        ]
                    }
                }
            ]
        });

        // ── Detail Row (Child Visits) ──
        $('#SalesVisitsTable tbody').on('click', 'td.details-control', function () {
            var tr = $(this).closest('tr');
            var row = dataTable.row(tr);

            if (row.child.isShown()) {
                row.child.hide();
                tr.removeClass('shown');
                $(this).find('.fa-chevron-down').removeClass('fa-chevron-down').addClass('fa-chevron-right');
            } else {
                // Close any other open detail row
                if (dataTable.row('.shown').length) {
                    $('.details-control', dataTable.row('.shown').node()).click();
                }

                // Show loading
                row.child('<div class="detail-wrapper text-center"><i class="fa fa-spinner fa-spin"></i> ' + app.localize('Loading') + '...</div>').show();
                tr.addClass('shown');
                $(this).find('.fa-chevron-right').removeClass('fa-chevron-right').addClass('fa-chevron-down');

                // Load child visits via AJAX
                var parentData = row.data();
                var parentId = parentData.salesVisit.id;
                var companyId = parentData.salesVisit.salesCompanyId;
                var companyName = parentData.salesCompanyName;

                _salesVisitsService.getChildVisits(parentId).done(function (childVisits) {
                    row.child(formatChildVisits(parentId, companyId, companyName, childVisits, parentData)).show();
                }).fail(function () {
                    row.child('<div class="detail-wrapper text-danger"><i class="fa fa-exclamation-triangle"></i> ' + app.localize('ErrorLoadingData') + '</div>').show();
                });
            }
        });

        function formatChildVisits(parentId, companyId, companyName, childVisits, parentData) {
            var html = '<div class="detail-wrapper">';
            html += '<div class="d-flex justify-content-between align-items-center mb-2">';
            html += '<strong style="color:#341F97;"><i class="fa fa-history mr-1"></i> ' + app.localize('VisitHistory') + ' — ' + escapeHtml(companyName) + '</strong>';

            if (_permissions.create) {
                html += '<button class="btn-log-new" data-parent-id="' + parentId + '" data-company-id="' + companyId + '">' +
                    '<i class="fa fa-plus mr-1"></i>' + app.localize('LogNewVisit') + '</button>';
            }
            html += '</div>';

            // ── Parent visit notes ──
            var parentNotes = parentData && parentData.salesVisit ? (parentData.salesVisit.notes || '') : '';
            if (parentNotes) {
                html += '<div style="background:#fff;border:1px solid #e0d6f7;border-radius:6px;padding:10px 12px;margin-bottom:10px;">';
                html += '<div style="font-size:11px;color:#6c757d;margin-bottom:4px;"><i class="fa fa-sticky-note mr-1" style="color:#341F97;"></i><strong>' + app.localize('Notes') + '</strong></div>';
                html += '<div style="font-size:13px;white-space:pre-wrap;word-break:break-word;">' + escapeHtml(parentNotes) + '</div>';
                html += '</div>';
            }

            // ── Child visits table ──
            if (childVisits && childVisits.length > 0) {
                html += '<table class="child-visits-table table table-sm table-bordered mb-0">';
                html += '<thead><tr>';
                html += '<th>' + app.localize('VisitDate') + '</th>';
                html += '<th>' + app.localize('VisitType') + '</th>';
                html += '<th>' + app.localize('Notes') + '</th>';
                html += '<th>' + app.localize('Actions') + '</th>';
                html += '</tr></thead><tbody>';

                var visitTypeMap = {
                    1: app.localize('NewVisit'),
                    2: app.localize('FollowUp'),
                    3: app.localize('Presentation'),
                    4: app.localize('Closing')
                };

                childVisits.forEach(function (child) {
                    var noteText = child.salesVisit.notes || '';
                    html += '<tr>';
                    html += '<td>' + (child.salesVisit.visitDate ? moment(child.salesVisit.visitDate).format('L LT') : '') + '</td>';
                    html += '<td>' + (visitTypeMap[child.salesVisit.visitType] || '') + '</td>';
                    html += '<td>' + escapeHtml(noteText.length > 80 ? noteText.substring(0, 80) + '...' : noteText) + '</td>';
                    html += '<td>';
                    html += '<a href="javascript:;" class="btn btn-sm btn-outline-primary edit-child-visit" data-id="' + child.salesVisit.id + '" title="' + app.localize('Edit') + '">';
                    html += '<i class="far fa-edit"></i></a>';
                    html += '</td>';
                    html += '</tr>';
                });

                html += '</tbody></table>';
            } else {
                html += '<div class="text-muted text-center p-3"><i class="fa fa-info-circle mr-1"></i>' + app.localize('NoChildVisits') + '</div>';
            }

            html += '</div>';
            return html;
        }

        function escapeHtml(text) {
            if (!text) return '';
            var map = { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#039;' };
            return text.replace(/[&<>"']/g, function (m) { return map[m]; });
        }

        // Log New Visit from detail row
        $(document).on('click', '.btn-log-new', function () {
            var parentId = $(this).data('parent-id');
            var companyId = $(this).data('company-id');
            _createOrEditModal.open({ salesCompanyId: companyId, parentId: parentId });
        });

        // Edit child visit from detail row
        $(document).on('click', '.edit-child-visit', function () {
            var id = $(this).data('id');
            _createOrEditModal.open({ id: id });
        });

        function getSalesVisits() {
            dataTable.ajax.reload();
        }

        function deleteSalesVisit(salesVisit) {
            abp.message.confirm(
                app.localize("SalesVisitDeleteWarningMessage", salesVisit.salesCompanyName),
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _salesVisitsService.delete({
                            id: salesVisit.salesVisit.id
                        }).done(function () {
                            getSalesVisits();
                            abp.notify.success(app.localize("SuccessfullyDeleted"));
                        });
                    }
                }
            );
        }

        function exportToExcel() {
            var filter = getFilter();
            _salesVisitsService.getSalesVisitsToExcel(filter)
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        }

        // Event handlers
        $('#CreateNewSalesVisitButton').click(function () {
            _createOrEditModal.open();
        });

        $('#GetSalesVisitsButton').click(function (e) {
            e.preventDefault();
            getSalesVisits();
        });

        $('#ExportToExcelButton').click(function () {
            exportToExcel();
        });

        // Filter change handlers
        _$salesUserFilter.change(function () {
            getSalesVisits();
        });

        _$companyFilter.change(function () {
            getSalesVisits();
        });

        _$outcomeFilter.change(function () {
            getSalesVisits();
        });

        _$visitTypeFilter.change(function () {
            getSalesVisits();
        });

        _$minVisitDateFilter.change(function () {
            getSalesVisits();
        });

        _$maxVisitDateFilter.change(function () {
            getSalesVisits();
        });

        // Advanced filters toggle
        $('#ShowAdvancedFiltersSpan').click(function () {
            $('#AdvacedAuditFiltersArea').slideDown();
            $(this).hide();
            $('#HideAdvancedFiltersSpan').show();
        });

        $('#HideAdvancedFiltersSpan').click(function () {
            $('#AdvacedAuditFiltersArea').slideUp();
            $(this).hide();
            $('#ShowAdvancedFiltersSpan').show();
        });

        // Modal events
        abp.event.on("app.createOrEditSalesVisitModalSaved", function () {
            getSalesVisits();
        });

        // Export all sales data (multi-sheet)
        $('#ExportAllSalesDataButton').click(function () {
            _salesVisitsService.getSalesDataToExcel()
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        // Initialize
        loadFilterData();
        _$salesVisitsTableFilter.focus();
    });
})();
