(function () {
    $(function () {

        var _$inspectionsTable = $('#InspectionsTable');
        var _inspectionsService = abp.services.app.inspections;
        var _entityTypeFullName = 'GRC.Inpection.Inspection';

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.Inspections.Create'),
            edit: abp.auth.hasPermission('Pages.Inspections.Edit'),
            'delete': abp.auth.hasPermission('Pages.Inspections.Delete')
        };

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Inspections/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Inspections/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditInspectionModal'
        });

        var _selectChecklistModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Inspections/GetInspectionChecklistModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Inspections/_GetInspectionChecklistModal.js',
            modalClass: 'SelectInspectionChecklistModal'
        });

        var _sendToExternalModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Inspections/SendToExternalModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Inspections/_SendToExternalModal.js',
            modalClass: 'SendToExternalModal'
        });

        var _sendToInternalModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Inspections/SendToInternalModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Inspections/_SendToInternalModal.js',
            modalClass: 'SendToInternalModal'
        });

        var _ncDetailsModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Inspections/NcDetailsModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Inspections/_NcDetailsModal.js',
            modalClass: 'NcDetailsModal',
            modalSize: 'modal-xl'
        });

        var _reportBuilderModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Inspections/ReportBuilderModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Inspections/_ReportBuilderModal.js',
            modalClass: 'ReportBuilderModal',
            modalSize: 'modal-lg'
        });

        // Expose modals globally for use from NC Details Modal
        window._sendToExternalModal = _sendToExternalModal;
        window._sendToInternalModal = _sendToInternalModal;

        var _entityTypeHistoryModal = app.modals.EntityTypeHistoryModal.create();

        function entityHistoryIsEnabled() {
            return abp.auth.hasPermission('Pages.Administration.AuditLogs') &&
                abp.custom.EntityHistory &&
                abp.custom.EntityHistory.IsEnabled &&
                _.filter(abp.custom.EntityHistory.EnabledEntities, entityType => entityType === _entityTypeFullName).length === 1;
        }

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var getMaxDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT23:59:59Z");
        }

        // Status rendering helper
        function renderStatus(status) {
            // Handle null, undefined, 0, or empty values
            if (status == null || status === 0 || status === '') {
                return '<span class="badge1 badge-secondary">' + app.localize('New') + '</span>';
            }
            switch (status) {
                case 1:
                    return '<span class="badge1 badge-warning">' + app.localize('Scheduled') + '</span>';
                case 2:
                    return '<span class="badge1 badge-info">' + app.localize('InProgress') + '</span>';
                case 3:
                    return '<span class="badge1 badge-success">' + app.localize('Completed') + '</span>';
                case 4:
                    return '<span class="badge1 badge-danger">' + app.localize('Cancelled') + '</span>';
                default:
                    return '<span class="badge1 badge-secondary">' + app.localize('New') + '</span>';
            }
        }

        // NC Status helper
        function getNcStatusClass(status) {
            switch (status) {
                case 1: return 'status-open';
                case 2: return 'status-inprogress';
                case 3: return 'status-closed';
                default: return '';
            }
        }

        function getNcStatusText(status) {
            switch (status) {
                case 1: return app.localize('Open');
                case 2: return app.localize('InProgress');
                case 3: return app.localize('Closed');
                default: return '-';
            }
        }

        // File status helper
        function getFileStatusClass(status) {
            switch (status) {
                case 1: return 'file-status-pending';
                case 2: return 'file-status-accepted';
                case 3: return 'file-status-rejected';
                default: return '';
            }
        }

        function getFileStatusText(status) {
            switch (status) {
                case 1: return app.localize('Pending');
                case 2: return app.localize('Accepted');
                case 3: return app.localize('Rejected');
                default: return '-';
            }
        }

        var dataTable = _$inspectionsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _inspectionsService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#InspectionsTableFilter').val(),
                        titleFilter: $('#TitleFilterId').val(),
                        minDateFilter: getDateFilter($('#MinDateFilterId')),
                        maxDateFilter: getMaxDateFilter($('#MaxDateFilterId')),
                        purposeFilter: $('#PurposeFilterId').val(),
                        organizationUnitDisplayNameFilter: $('#OrganizationUnitDisplayNameFilterId').val()
                    };
                }
            },
            columnDefs: [
                {
                    targets: 0,
                    className: 'details-control',
                    orderable: false,
                    data: null,
                    defaultContent: ''
                },
                {
                    targets: 1,
                    data: "inspection.title",
                    name: "title"
                },
                {
                    targets: 2,
                    data: "inspection.date",
                    name: "date",
                    render: function (date) {
                        if (date) {
                            return moment(date).format('L');
                        }
                        return "";
                    }
                },
                {
                    targets: 3,
                    data: "inspectionTypeTitle",
                    name: "inspectionTypeFk.title",
                    render: function (data) {
                        return data || '-';
                    }
                },
                {
                    targets: 4,
                    data: "inspectionLocationTitle",
                    name: "inspectionLocationFk.title",
                    render: function (data) {
                        return data || '-';
                    }
                },
                {
                    targets: 5,
                    data: "organizationUnitDisplayName",
                    name: "organizationUnitFk.displayName",
                    render: function (data) {
                        return data || '-';
                    }
                },
                {
                    targets: 6,
                    data: "inspection.status",
                    name: "status",
                    render: function (status) {
                        return renderStatus(status);
                    }
                },
                {
                    targets: 7,
                    data: "inspection.checklistId",
                    name: "checklistId",
                    orderable: false,
                    render: function (checklistId) {
                        if (checklistId) {
                            return '<span class="text-success" title="' + app.localize('ChecklistAttached') + '"><i class="fas fa-clipboard-check fa-lg"></i></span>';
                        }
                        return '<span class="text-muted" title="' + app.localize('NoChecklist') + '"><i class="fas fa-clipboard fa-lg"></i></span>';
                    }
                },
                {
                    width: 120,
                    targets: 8,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                        cssClass: 'btn btn-brand dropdown-toggle',
                        text: '<i class="fa fa-cog"></i> ' + app.localize('Actions') + ' <span class="caret"></span>',
                        items: [
                            {
                                text: app.localize('Edit'),
                                iconStyle: 'far fa-edit mr-2',
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal.open({ id: data.record.inspection.id });
                                }
                            },
                            {
                                text: app.localize('Checklist'),
                                iconStyle: 'fas fa-clipboard-list mr-2',
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    var inspectionId = data.record.inspection.id;
                                    var checklistId = data.record.inspection.checklistId;

                                    if (checklistId) {
                                        // Checklist already attached - go to execution page
                                        window.location.href = abp.appPath + 'App/Inspections/ExecuteVisualChecklist?inspectionId=' + inspectionId;
                                    } else {
                                        // No checklist - open selection modal
                                        _selectChecklistModal.open({ inspectionId: inspectionId });
                                    }
                                }
                            },
                            {
                                text: app.localize('PrintReport'),
                                iconStyle: 'fas fa-print mr-2',
                                visible: function (data) {
                                    // Only show if inspection has a checklist attached
                                    return data.record.inspection.checklistId != null;
                                },
                                action: function (data) {
                                    var inspectionId = data.record.inspection.id;
                                    // Open print report in new window
                                    window.open(abp.appPath + 'App/Inspections/PrintReport?inspectionId=' + inspectionId, '_blank');
                                }
                            },
                            {
                                text: app.localize('ReportBuilder'),
                                iconStyle: 'fas fa-cogs mr-2',
                                visible: function (data) {
                                    // Only show if inspection has a checklist attached
                                    return data.record.inspection.checklistId != null;
                                },
                                action: function (data) {
                                    var inspectionId = data.record.inspection.id;
                                    var checklistId = data.record.inspection.checklistId;
                                    _reportBuilderModal.open({ inspectionId: inspectionId, checklistId: checklistId });
                                }
                            },
                            {
                                text: app.localize('History'),
                                iconStyle: 'fas fa-history mr-2',
                                visible: function () {
                                    return entityHistoryIsEnabled();
                                },
                                action: function (data) {
                                    _entityTypeHistoryModal.open({
                                        entityTypeFullName: _entityTypeFullName,
                                        entityId: data.record.inspection.id
                                    });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                iconStyle: 'far fa-trash-alt mr-2',
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteInspection(data.record.inspection);
                                }
                            }
                        ]
                    }
                }
            ]
        });

        // Expandable row click handler
        $('#InspectionsTable tbody').on('click', 'td.details-control', function () {
            var tr = $(this).closest('tr');
            var row = dataTable.row(tr);

            if (row.child.isShown()) {
                // Close the row
                row.child.hide();
                tr.removeClass('shown');
            } else {
                // Close any other open rows first
                if (dataTable.row('.shown').length) {
                    $('.details-control', dataTable.row('.shown').node()).click();
                }

                // Open this row
                row.child(formatExpandedRow(row.data())).show();
                tr.addClass('shown');

                // Initialize tabs in the expanded row
                initExpandedRowTabs(row.data().inspection.id);
            }
        });

        // Format the expanded row content
        function formatExpandedRow(rowData) {
            var inspectionId = rowData.inspection.id;

            var html = '<div class="p-3 details-row">' +
                '<ul class="nav nav-tabs" id="inspectionDetailTabs_' + inspectionId + '" role="tablist">' +
                '<li class="nav-item">' +
                '<a class="nav-link active" data-toggle="tab" href="#dashboardTab_' + inspectionId + '" role="tab">' +
                '<i class="fas fa-tachometer-alt"></i> ' + app.localize('Dashboard') + '</a>' +
                '</li>' +
                '<li class="nav-item">' +
                '<a class="nav-link" data-toggle="tab" href="#ncTab_' + inspectionId + '" role="tab">' +
                '<i class="fas fa-exclamation-triangle"></i> ' + app.localize('NonConformities') + '</a>' +
                '</li>' +
                '<li class="nav-item">' +
                '<a class="nav-link" data-toggle="tab" href="#commTab_' + inspectionId + '" role="tab">' +
                '<i class="fas fa-comments"></i> ' + app.localize('Communication') + '</a>' +
                '</li>' +
                '<li class="nav-item">' +
                '<a class="nav-link" data-toggle="tab" href="#filesTab_' + inspectionId + '" role="tab">' +
                '<i class="fas fa-file-alt"></i> ' + app.localize('Files') + '</a>' +
                '</li>' +
                '</ul>' +
                '<div class="tab-content p-3 border border-top-0">' +
                '<div class="tab-pane fade show active" id="dashboardTab_' + inspectionId + '" role="tabpanel">' +
                '<div class="text-center"><i class="fas fa-spinner fa-spin"></i> ' + app.localize('Loading') + '...</div>' +
                '</div>' +
                '<div class="tab-pane fade" id="ncTab_' + inspectionId + '" role="tabpanel">' +
                '<div class="text-center"><i class="fas fa-spinner fa-spin"></i> ' + app.localize('Loading') + '...</div>' +
                '</div>' +
                '<div class="tab-pane fade" id="commTab_' + inspectionId + '" role="tabpanel">' +
                '<div class="text-center"><i class="fas fa-spinner fa-spin"></i> ' + app.localize('Loading') + '...</div>' +
                '</div>' +
                '<div class="tab-pane fade" id="filesTab_' + inspectionId + '" role="tabpanel">' +
                '<div class="text-center"><i class="fas fa-spinner fa-spin"></i> ' + app.localize('Loading') + '...</div>' +
                '</div>' +
                '</div>' +
                '</div>';

            return html;
        }

        // Initialize tabs and load data
        function initExpandedRowTabs(inspectionId) {
            // Load Dashboard tab data immediately
            loadDashboardTab(inspectionId);

            // Load other tabs on click
            $('#inspectionDetailTabs_' + inspectionId + ' a[data-toggle="tab"]').on('shown.bs.tab', function (e) {
                var target = $(e.target).attr('href');
                if (target === '#ncTab_' + inspectionId) {
                    loadNonConformitiesTab(inspectionId);
                } else if (target === '#commTab_' + inspectionId) {
                    loadCommunicationsTab(inspectionId);
                } else if (target === '#filesTab_' + inspectionId) {
                    loadFilesTab(inspectionId);
                }
            });
        }

        // Load Dashboard Tab
        function loadDashboardTab(inspectionId) {
            _inspectionsService.getInspectionDashboard(inspectionId).done(function (data) {
                var html = '<div class="row">' +
                    '<div class="col-md-3"><div class="stat-card stat-compliant">' +
                    '<div class="stat-value">' + data.compliantCount + '</div>' +
                    '<div class="stat-label">' + app.localize('Compliant') + '</div></div></div>' +
                    '<div class="col-md-3"><div class="stat-card stat-noncompliant">' +
                    '<div class="stat-value">' + data.nonCompliantCount + '</div>' +
                    '<div class="stat-label">' + app.localize('NonCompliant') + '</div></div></div>' +
                    '<div class="col-md-3"><div class="stat-card stat-notapplicable">' +
                    '<div class="stat-value">' + data.notApplicableCount + '</div>' +
                    '<div class="stat-label">' + app.localize('NotApplicable') + '</div></div></div>' +
                    '<div class="col-md-3"><div class="stat-card stat-notaudited">' +
                    '<div class="stat-value">' + data.notAuditedCount + '</div>' +
                    '<div class="stat-label">' + app.localize('NotAudited') + '</div></div></div>' +
                    '</div>' +
                    '<div class="row mt-3">' +
                    '<div class="col-md-4">' +
                    '<div class="card"><div class="card-body text-center">' +
                    '<h5>' + app.localize('Progress') + '</h5>' +
                    '<h2>' + data.progressRate + '%</h2>' +
                    '<small>' + data.answeredCount + '/' + data.totalQuestions + ' ' + app.localize('Questions') + '</small>' +
                    '</div></div></div>' +
                    '<div class="col-md-4">' +
                    '<div class="card"><div class="card-body text-center">' +
                    '<h5>' + app.localize('ComplianceRate') + '</h5>' +
                    '<h2>' + data.complianceRate + '%</h2>' +
                    '</div></div></div>' +
                    '<div class="col-md-4">' +
                    '<div class="card"><div class="card-body text-center">' +
                    '<h5>' + app.localize('OpenNonConformities') + '</h5>' +
                    '<h2 class="text-danger">' + data.openNcCount + '</h2>' +
                    '<small>' + app.localize('InProgress') + ': ' + data.inProgressNcCount + ' | ' + app.localize('Closed') + ': ' + data.closedNcCount + '</small>' +
                    '</div></div></div>' +
                    '</div>';

                if (data.pendingExternalCount > 0 || data.pendingEvidenceReviewCount > 0) {
                    html += '<div class="alert alert-warning mt-3">' +
                        '<i class="fas fa-exclamation-triangle"></i> ';
                    if (data.pendingExternalCount > 0) {
                        html += data.pendingExternalCount + ' ' + app.localize('PendingExternalResponses') + '. ';
                    }
                    if (data.pendingEvidenceReviewCount > 0) {
                        html += data.pendingEvidenceReviewCount + ' ' + app.localize('EvidencePendingReview') + '.';
                    }
                    html += '</div>';
                }

                $('#dashboardTab_' + inspectionId).html(html);
            }).fail(function () {
                $('#dashboardTab_' + inspectionId).html('<div class="alert alert-danger">' + app.localize('ErrorLoadingData') + '</div>');
            });
        }

        // Load Non-Conformities Tab
        function loadNonConformitiesTab(inspectionId) {
            _inspectionsService.getNonConformitiesList(inspectionId).done(function (data) {
                if (!data || data.length === 0) {
                    $('#ncTab_' + inspectionId).html('<div class="text-center text-muted py-4">' +
                        '<i class="fas fa-check-circle fa-3x mb-3"></i><br>' +
                        app.localize('NoNonConformitiesFound') + '</div>');
                    return;
                }

                // Filter tabs
                var html = '<div class="nc-filter-tabs mb-3">' +
                    '<button class="btn btn-sm nc-filter-btn active" data-filter="all">' + app.localize('All') + '</button>' +
                    '<button class="btn btn-sm nc-filter-btn" data-filter="1">' + app.localize('Open') + '</button>' +
                    '<button class="btn btn-sm nc-filter-btn" data-filter="2">' + app.localize('InProgress') + '</button>' +
                    '<button class="btn btn-sm nc-filter-btn" data-filter="3">' + app.localize('Closed') + '</button>' +
                    '</div>';

                html += '<div class="nc-list">';
                data.forEach(function (nc) {
                    var statusBadgeClass = nc.status === 1 ? 'badge-open' : nc.status === 2 ? 'badge-inprogress' : 'badge-closed';

                    html += '<div class="nc-card-item" data-status="' + nc.status + '">' +
                        '<div class="nc-card-header">' +
                        '<h5 class="nc-card-title">' + nc.title + '</h5>' +
                        '<span class="nc-status-badge ' + statusBadgeClass + '">' + getNcStatusText(nc.status) + '</span>' +
                        '</div>' +
                        '<p class="nc-card-description">' + (nc.description || '-') + '</p>' +
                        '<div class="nc-card-meta">' +
                        '<span><i class="far fa-calendar-alt"></i> ' + app.localize('Reported') + ': ' + moment(nc.reportedAt).format('DD MMM YYYY') + '</span>' +
                        '<span><i class="fas fa-user"></i> ' + app.localize('ReportedBy') + ': ' + nc.reportedBy + '</span>' +
                        '<span><i class="fas fa-map-marker-alt"></i> ' + app.localize('Location') + ': ' + (nc.location || '-') + '</span>' +
                        '</div>';

                    // External Feedback Received box
                    if (nc.hasExternalAccess && nc.latestExternalMessage) {
                        html += '<div class="nc-external-feedback">' +
                            '<strong>' + app.localize('ExternalFeedbackReceived') + ':</strong> "' + nc.latestExternalMessage + '"' +
                            '</div>';
                    }

                    // Action buttons
                    html += '<div class="nc-card-actions">';

                    if (nc.status !== 3) { // Not closed
                        html += '<button class="btn btn-sm btn-outline-primary btn-send-external" data-inspection-id="' + inspectionId + '" data-nc-id="' + nc.ncId + '">' +
                            '<i class="fas fa-external-link-alt"></i> ' + app.localize('SendToExternal') + '</button> ';

                        html += '<button class="btn btn-sm btn-outline-info btn-send-internal" data-inspection-id="' + inspectionId + '" data-nc-id="' + nc.ncId + '">' +
                            '<i class="fas fa-users"></i> ' + app.localize('SendToInternal') + '</button> ';

                        html += '<button class="btn btn-sm btn-success btn-close-nc" data-inspection-id="' + inspectionId + '" data-nc-id="' + nc.ncId + '">' +
                            '<i class="fas fa-check"></i> ' + app.localize('Close') + '</button> ';
                    }

                    html += '<button class="btn btn-sm btn-outline-secondary btn-view-nc" data-inspection-id="' + inspectionId + '" data-nc-id="' + nc.ncId + '">' +
                        '<i class="fas fa-eye"></i> ' + app.localize('ViewDetails') + '</button>';

                    html += '</div></div>';
                });
                html += '</div>';

                $('#ncTab_' + inspectionId).html(html);

                // Filter functionality
                $('#ncTab_' + inspectionId + ' .nc-filter-btn').on('click', function () {
                    var filter = $(this).data('filter');
                    $('#ncTab_' + inspectionId + ' .nc-filter-btn').removeClass('active');
                    $(this).addClass('active');

                    if (filter === 'all') {
                        $('#ncTab_' + inspectionId + ' .nc-card-item').show();
                    } else {
                        $('#ncTab_' + inspectionId + ' .nc-card-item').hide();
                        $('#ncTab_' + inspectionId + ' .nc-card-item[data-status="' + filter + '"]').show();
                    }
                });

            }).fail(function () {
                $('#ncTab_' + inspectionId).html('<div class="alert alert-danger">' + app.localize('ErrorLoadingData') + '</div>');
            });
        }

        // Use event delegation for NC tab buttons (fixes closure issues with dynamic content)
        $(document).on('click', '.btn-send-external', function (e) {
            e.preventDefault();
            var inspectionId = $(this).data('inspection-id');
            var ncId = $(this).data('nc-id');
            if (inspectionId && ncId) {
                _sendToExternalModal.open({ inspectionId: inspectionId, ncId: ncId });
            }
        });

        $(document).on('click', '.btn-send-internal', function (e) {
            e.preventDefault();
            var inspectionId = $(this).data('inspection-id');
            var ncId = $(this).data('nc-id');
            if (inspectionId && ncId) {
                _sendToInternalModal.open({ inspectionId: inspectionId, ncId: ncId });
            }
        });

        $(document).on('click', '.nc-card-actions .btn-view-nc', function (e) {
            e.preventDefault();
            var inspectionId = $(this).data('inspection-id');
            var ncId = $(this).data('nc-id');
            if (inspectionId && ncId) {
                _ncDetailsModal.open({ inspectionId: inspectionId, ncId: ncId });
            }
        });

        $(document).on('click', '.btn-close-nc', function (e) {
            e.preventDefault();
            var inspectionId = $(this).data('inspection-id');
            var ncId = $(this).data('nc-id');
            if (inspectionId && ncId) {
                closeNonConformity(inspectionId, ncId);
            }
        });

        // Close Non-Conformity
        function closeNonConformity(inspectionId, ncId) {
            abp.message.confirm(
                app.localize('AreYouSureToCloseNc'),
                app.localize('CloseNonConformity'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        abp.message.prompt(app.localize('EnterClosureComment'), app.localize('ClosureComment'), function (comment) {
                            if (comment) {
                                abp.ui.setBusy();
                                _inspectionsService.closeNc({
                                    inspectionId: inspectionId,
                                    ncId: ncId,
                                    closureComment: comment
                                }).done(function () {
                                    abp.ui.clearBusy();
                                    abp.notify.success(app.localize('NcClosedSuccessfully'));
                                    loadNonConformitiesTab(inspectionId);
                                }).fail(function () {
                                    abp.ui.clearBusy();
                                });
                            }
                        });
                    }
                }
            );
        }

        // Load Communications Tab
        function loadCommunicationsTab(inspectionId) {
            // First get NC list for the dropdown
            _inspectionsService.getNonConformitiesList(inspectionId).done(function (ncList) {
                // Then get communications
                _inspectionsService.getAllCommunications(inspectionId).done(function (data) {
                    var html = '';

                    // Message Input Section (always show if there are NCs)
                    if (ncList && ncList.length > 0) {
                        html += '<div class="comm-input-section">' +
                            '<h6><i class="fas fa-plus-circle"></i> ' + app.localize('AddCommunication') + '</h6>' +
                            '<div class="row">' +
                            '<div class="col-md-4">' +
                            '<div class="form-group">' +
                            '<label>' + app.localize('SelectNonConformity') + '</label>' +
                            '<select id="commNcSelect_' + inspectionId + '" class="form-control comm-nc-select">' +
                            '<option value="">' + app.localize('SelectNonConformity') + '</option>';

                        ncList.forEach(function (nc) {
                            html += '<option value="' + nc.ncId + '">' + nc.title + '</option>';
                        });

                        html += '</select>' +
                            '</div>' +
                            '</div>' +
                            '<div class="col-md-8">' +
                            '<div class="form-group">' +
                            '<label>' + app.localize('Message') + '</label>' +
                            '<textarea id="commMessage_' + inspectionId + '" class="form-control" rows="3" placeholder="' + app.localize('EnterYourMessage') + '"></textarea>' +
                            '</div>' +
                            '</div>' +
                            '</div>' +
                            '<div class="text-right">' +
                            '<button type="button" class="btn btn-primary btn-send-communication" data-inspection-id="' + inspectionId + '">' +
                            '<i class="fas fa-paper-plane"></i> ' + app.localize('Send') + '</button>' +
                            '</div>' +
                            '</div>';
                    }

                    // Communications List
                    if (!data || data.length === 0) {
                        html += '<div class="text-center text-muted py-4">' +
                            '<i class="fas fa-comments fa-3x mb-3"></i><br>' +
                            app.localize('NoCommunicationsYet') + '</div>';
                    } else {
                        data.forEach(function (ncComm) {
                            html += '<div class="comm-thread">' +
                                '<div class="comm-thread-header"><i class="fas fa-exclamation-triangle text-danger"></i> ' + ncComm.ncTitle + '</div>' +
                                '<div class="comm-thread-messages">';

                            ncComm.communications.forEach(function (comm) {
                                var isExternal = comm.isExternal;
                                html += '<div class="comm-message ' + (isExternal ? 'external' : 'internal') + '">' +
                                    '<div class="d-flex justify-content-between">' +
                                    '<strong>' + comm.userName + (isExternal ? ' <span class="badge1 badge-secondary">' + app.localize('External') + '</span>' : '') + '</strong>' +
                                    '<small class="text-muted">' + moment(comm.timestamp).format('L LT') + '</small>' +
                                    '</div>' +
                                    '<div class="mt-1">' + comm.message + '</div>';

                                if (comm.attachmentIds && comm.attachmentIds.length > 0) {
                                    html += '<div class="mt-1"><small><i class="fas fa-paperclip"></i> ' + comm.attachmentIds.length + ' ' + app.localize('Attachments') + '</small></div>';
                                }

                                html += '</div>';
                            });

                            html += '</div></div>';
                        });
                    }

                    $('#commTab_' + inspectionId).html(html);
                }).fail(function () {
                    $('#commTab_' + inspectionId).html('<div class="alert alert-danger">' + app.localize('ErrorLoadingData') + '</div>');
                });
            }).fail(function () {
                $('#commTab_' + inspectionId).html('<div class="alert alert-danger">' + app.localize('ErrorLoadingData') + '</div>');
            });
        }

        // Send Communication button handler
        $(document).on('click', '.btn-send-communication', function (e) {
            e.preventDefault();
            var inspectionId = $(this).data('inspection-id');
            var ncId = $('#commNcSelect_' + inspectionId).val();
            var message = $('#commMessage_' + inspectionId).val();

            if (!ncId) {
                abp.notify.warn(app.localize('PleaseSelectNonConformity'));
                return;
            }

            if (!message || message.trim() === '') {
                abp.notify.warn(app.localize('PleaseEnterMessage'));
                return;
            }

            abp.ui.setBusy();
            _inspectionsService.addCommunication({
                inspectionId: inspectionId,
                ncId: ncId,
                message: message
            }).done(function () {
                abp.ui.clearBusy();
                abp.notify.success(app.localize('MessageSentSuccessfully'));
                // Clear the form
                $('#commNcSelect_' + inspectionId).val('');
                $('#commMessage_' + inspectionId).val('');
                // Reload communications
                loadCommunicationsTab(inspectionId);
            }).fail(function () {
                abp.ui.clearBusy();
            });
        });

        // Load Files Tab
        function loadFilesTab(inspectionId) {
            _inspectionsService.getAllFiles(inspectionId).done(function (data) {
                if (!data || !data.files || data.files.length === 0) {
                    $('#filesTab_' + inspectionId).html('<div class="text-center text-muted py-4">' +
                        '<i class="fas fa-file-alt fa-3x mb-3"></i><br>' +
                        app.localize('NoFilesUploaded') + '</div>');
                    return;
                }

                var html = '<div class="table-responsive"><table class="table table-sm table-hover">' +
                    '<thead><tr>' +
                    '<th>' + app.localize('FileName') + '</th>' +
                    '<th>' + app.localize('NonConformity') + '</th>' +
                    '<th>' + app.localize('UploadedBy') + '</th>' +
                    '<th>' + app.localize('UploadedAt') + '</th>' +
                    '<th>' + app.localize('Status') + '</th>' +
                    '<th>' + app.localize('Actions') + '</th>' +
                    '</tr></thead><tbody>';

                data.files.forEach(function (file) {
                    html += '<tr>' +
                        '<td><i class="fas fa-file"></i> ' + file.fileName + '</td>' +
                        '<td>' + file.ncTitle + '</td>' +
                        '<td>' + file.uploadedBy + (file.isExternal ? ' <span class="badge1 badge-secondary">' + app.localize('External') + '</span>' : '') + '</td>' +
                        '<td>' + moment(file.uploadedAt).format('L LT') + '</td>' +
                        '<td><span class="' + getFileStatusClass(file.status) + ' file-status">' + getFileStatusText(file.status) + '</span></td>' +
                        '<td>' +
                        '<a href="' + file.blobUrl + '" target="_blank" class="btn btn-sm btn-outline-primary"><i class="fas fa-download"></i></a> ';

                    if (file.status === 1 && _permissions.edit) {
                        html += '<button class="btn btn-sm btn-success btn-accept-file" data-inspection-id="' + inspectionId + '" data-nc-id="' + file.ncId + '" data-file-id="' + file.id + '"><i class="fas fa-check"></i></button> ' +
                            '<button class="btn btn-sm btn-danger btn-reject-file" data-inspection-id="' + inspectionId + '" data-nc-id="' + file.ncId + '" data-file-id="' + file.id + '"><i class="fas fa-times"></i></button>';
                    }

                    html += '</td></tr>';
                });

                html += '</tbody></table></div>';

                $('#filesTab_' + inspectionId).html(html);

                // Bind file review events
                $('#filesTab_' + inspectionId + ' .btn-accept-file').on('click', function () {
                    var btn = $(this);
                    reviewEvidence(btn.data('inspection-id'), btn.data('nc-id'), btn.data('file-id'), true);
                });

                $('#filesTab_' + inspectionId + ' .btn-reject-file').on('click', function () {
                    var btn = $(this);
                    abp.message.prompt(app.localize('EnterRejectionReason'), function (reason) {
                        if (reason) {
                            reviewEvidence(btn.data('inspection-id'), btn.data('nc-id'), btn.data('file-id'), false, reason);
                        }
                    });
                });
            }).fail(function () {
                $('#filesTab_' + inspectionId).html('<div class="alert alert-danger">' + app.localize('ErrorLoadingData') + '</div>');
            });
        }

        // Review evidence file
        function reviewEvidence(inspectionId, ncId, fileId, accept, comment) {
            abp.ui.setBusy();
            _inspectionsService.reviewEvidence({
                inspectionId: inspectionId,
                ncId: ncId,
                fileId: fileId,
                accept: accept,
                comment: comment || ''
            }).done(function () {
                abp.ui.clearBusy();
                abp.notify.success(app.localize('SuccessfullySaved'));
                loadFilesTab(inspectionId);
            }).fail(function () {
                abp.ui.clearBusy();
            });
        }

        function getInspections() {
            dataTable.ajax.reload();
        }

        function deleteInspection(inspection) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _inspectionsService.delete({
                            id: inspection.id
                        }).done(function () {
                            getInspections(true);
                            abp.notify.success(app.localize('SuccessfullyDeleted'));
                        });
                    }
                }
            );
        }

        $('#ShowAdvancedFiltersSpan').click(function () {
            $('#ShowAdvancedFiltersSpan').hide();
            $('#HideAdvancedFiltersSpan').show();
            $('#AdvacedAuditFiltersArea').slideDown();
        });

        $('#HideAdvancedFiltersSpan').click(function () {
            $('#HideAdvancedFiltersSpan').hide();
            $('#ShowAdvancedFiltersSpan').show();
            $('#AdvacedAuditFiltersArea').slideUp();
        });

        $('#CreateNewInspectionButton').click(function () {
            _createOrEditModal.open();
        });

        abp.event.on('app.createOrEditInspectionModalSaved', function () {
            getInspections();
        });

        abp.event.on('app.inspectionChecklistAttached', function (data) {
            getInspections();
            if (data && data.inspectionId) {
                // Redirect to checklist execution page
                window.location.href = abp.appPath + 'App/Inspections/ExecuteVisualChecklist?inspectionId=' + data.inspectionId;
            }
        });

        abp.event.on('app.sendToExternalSaved', function (data) {
            if (data && data.inspectionId) {
                loadNonConformitiesTab(data.inspectionId);
            }
        });

        abp.event.on('app.sendToInternalSaved', function (data) {
            if (data && data.inspectionId) {
                loadNonConformitiesTab(data.inspectionId);
            }
        });

        // NC closed event from modal
        $(document).on('ncClosed', function (e, data) {
            if (data && data.inspectionId) {
                loadNonConformitiesTab(data.inspectionId);
                loadDashboardTab(data.inspectionId);
            }
        });

        // NC updated event from modal
        $(document).on('ncUpdated', function (e, data) {
            if (data && data.inspectionId) {
                loadNonConformitiesTab(data.inspectionId);
            }
        });

        $('#GetInspectionsButton').click(function (e) {
            e.preventDefault();
            getInspections();
        });

        $('#InspectionsTableFilter').keypress(function (e) {
            if (e.which === 13) {
                e.preventDefault();
                getInspections();
            }
        });

        // Reports Tab functionality
        $('#reports-tab').on('shown.bs.tab', function () {
            loadInspectionTypes();
        });

        function loadInspectionTypes() {
            _inspectionsService.getAllInspectionTypeForTableDropdown().done(function (data) {
                var select = $('#ReportInspectionType');
                select.empty();
                select.append('<option value="">' + app.localize('All') + '</option>');
                data.forEach(function (item) {
                    select.append('<option value="' + item.id + '">' + item.displayName + '</option>');
                });
            });
        }

        $('#GenerateReportBtn').click(function () {
            // TODO: Implement report generation
            abp.notify.info(app.localize('ReportGenerationNotImplemented'));
        });

    });
})();
