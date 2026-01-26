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
            if (status == null) return '<span class="badge badge-secondary">-</span>';
            switch (status) {
                case 1:
                    return '<span class="badge badge-primary">' + app.localize('Scheduled') + '</span>';
                case 2:
                    return '<span class="badge badge-info">' + app.localize('InProgress') + '</span>';
                case 3:
                    return '<span class="badge badge-warning">' + app.localize('OnHold') + '</span>';
                case 4:
                    return '<span class="badge badge-secondary">' + app.localize('Completed') + '</span>';
                case 5:
                    return '<span class="badge badge-success">' + app.localize('Passed') + '</span>';
                case 6:
                    return '<span class="badge badge-danger">' + app.localize('Failed') + '</span>';
                case 7:
                    return '<span class="badge badge-dark">' + app.localize('ReInspection') + '</span>';
                case 8:
                    return '<span class="badge badge-secondary">' + app.localize('Cancelled') + '</span>';
                default:
                    return '<span class="badge badge-secondary">' + status + '</span>';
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
                    data: "inspection.title",
                    name: "title"
                },
                {
                    targets: 1,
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
                    targets: 2,
                    data: "inspectionTypeTitle",
                    name: "inspectionTypeFk.title",
                    render: function (data) {
                        return data || '-';
                    }
                },
                {
                    targets: 3,
                    data: "inspectionLocationTitle",
                    name: "inspectionLocationFk.title",
                    render: function (data) {
                        return data || '-';
                    }
                },
                {
                    targets: 4,
                    data: "organizationUnitDisplayName",
                    name: "organizationUnitFk.displayName",
                    render: function (data) {
                        return data || '-';
                    }
                },
                {
                    targets: 5,
                    data: "inspection.purpose",
                    name: "purpose",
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
                    width: 120,
                    targets: 7,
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

    });
})();
